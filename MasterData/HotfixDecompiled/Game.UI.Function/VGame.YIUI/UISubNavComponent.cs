namespace VGame.YIUI
{
	public class UISubNavComponent : Entity, IAwake, IDestroy
	{
		internal List<SubNavInfo> _subNavInfos;

		internal int _currentLayer;

		internal Dictionary<int, Entity> _currentSub = new Dictionary<int, Entity>();
	}
}
