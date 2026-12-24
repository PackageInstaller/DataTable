namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	public class UIRedDotComponent : Entity, IAwake
	{
		public Dictionary<int, RedDotData> m_AllRedDotData = new Dictionary<int, RedDotData>();

		public IReadOnlyDictionary<int, RedDotData> AllRedDotData => m_AllRedDotData;
	}
}
