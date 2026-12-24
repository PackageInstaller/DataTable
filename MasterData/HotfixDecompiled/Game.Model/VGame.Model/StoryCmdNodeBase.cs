namespace VGame.Model
{
	public abstract class StoryCmdNodeBase : TriggerNode
	{
		[fsSerializeAs("CmdNodeID")]
		[fsHideInInspector]
		[Name("功能节点ID", 0)]
		[MemoryPackOrder(-2)]
		public int CmdNodeID;

		[fsSerializeAs("ExclusionGroup")]
		[Name("互斥组(0表示无互斥关系)", 0)]
		[MemoryPackOrder(-1)]
		public int ExclusionGroup;

		public virtual StoryServersCmdData GetCmdData()
		{
			return null;
		}
	}
}
