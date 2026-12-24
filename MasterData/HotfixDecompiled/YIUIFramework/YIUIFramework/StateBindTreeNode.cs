namespace YIUIFramework
{
	public class StateBindTreeNode
	{
		[SerializeField]
		public Dict_string_int RuntimeStateBindRecorderDic = new Dict_string_int();

		[SerializeReference]
		public RefDict_string_StateBindTreeNode stateBindTreeNodesDic = new RefDict_string_StateBindTreeNode();

		public void SetRuntimeBindState(string key, int state)
		{
			if (WrappersManagerImpl.IsPatched(1479))
			{
				WrappersManagerImpl.GetPatch(1479).__Gen_Wrap_184(this, key, state);
			}
			else if (state == 0)
			{
				RuntimeStateBindRecorderDic.Remove(key);
			}
			else
			{
				RuntimeStateBindRecorderDic[key] = state;
			}
		}
	}
}
