namespace YIUIFramework
{
	[Serializable]
	public class RedDotKeyData
	{
		[OdinSerialize]
		public int Id { get; internal set; } = 1;

		[OdinSerialize]
		public string Des { get; internal set; }

		private RedDotKeyData()
		{
		}

		public RedDotKeyData(int id)
		{
			Id = id;
		}

		public RedDotKeyData(int id, string des)
		{
			Id = id;
			Des = des;
		}

		internal void ChangeDes(string des)
		{
			if (WrappersManagerImpl.IsPatched(2789))
			{
				WrappersManagerImpl.GetPatch(2789).__Gen_Wrap_12(this, des);
			}
			else
			{
				Des = des;
			}
		}
	}
}
