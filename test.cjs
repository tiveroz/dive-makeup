// Run with node test.cjs. Simulated DOM, directory handles and clock.
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
const nodes={}, timers=new Set();
function element(){
 return {children:[],value:'',checkValidity:()=>true,append(...items){this.children.push(...items)},
 prepend(item){this.children.unshift(item)},replaceChildren(){this.children=[]}};
}
const document={body:element(),getElementById:id=>nodes[id]??=element(),createElement:element};
const files=new Map([['dive.exe',1]]);
const context=vm.createContext({document,window:{showDirectoryPicker:async()=>({
 name:'Example',async *entries(){for(const [name,size] of files)yield [name,{kind:'file',getFile:async()=>({size,lastModified:1})}]}
})},setInterval(fn){timers.add(fn);return fn},clearInterval(fn){timers.delete(fn)}});
const run=code=>vm.runInContext(code,context);
run(fs.readFileSync(__dirname+'/Watch.html','utf8').split('<script>')[1].split('</script>')[0]);
(async()=>{
 document.getElementById('quiet').value='15';
 await nodes.pick.onclick();
 assert.match(nodes.checks.textContent,/Missing/);
 files.set('export.las',2);await run('scan()');
 assert.match(nodes.feed.children[0].textContent,/export.las/);
 run('last-=910000');await run('scan()');await run('scan()');
 assert.equal(nodes.feed.children.length,2);
 files.set('export.las',3);await run('scan()');
 assert.equal(run('warned'),false);
 files.delete('export.las');await run('scan()');
 assert.match(nodes.feed.children[0].textContent,/1 removed/);
 nodes.clear.onclick();
 document.getElementById('task').value='Review';
 document.getElementById('due').value='2020-01-01T12:00';
 nodes.add.onclick();run('checkDue()');
 assert.equal(nodes.feed.children.length,1);
 assert.match(nodes.feed.children[0].textContent,/Review/);
 const pending=run('scan()');nodes.stop.onclick();await pending;
 assert.equal(timers.size,0);
 assert.ok(run('folder===null && prior===null && !reminders.length'));
 assert.equal(nodes.feed.children.length,0);
 console.log('PASS');
})().catch(e=>{console.error(e);process.exitCode=1});
