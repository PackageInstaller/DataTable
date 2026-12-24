namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[RequiredByNativeCode]
	public class ResourceRequest : AsyncOperation
	{
		internal string m_Path;

		internal Type m_Type;

		public Object asset => GetResult();

		protected virtual Object GetResult()
		{
			return Resources.Load(m_Path, m_Type);
		}
	}
}
