namespace Bright.Config
{
	public abstract class TableBase
	{
		public abstract string NameSpace { get; }

		public virtual IEnumerable RefTbDropDown()
		{
			return null;
		}

		public virtual IEnumerable GetDataList()
		{
			return null;
		}

		public virtual void OnExport()
		{
		}
	}
}
