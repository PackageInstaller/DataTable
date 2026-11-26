using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class HomeStrollRole : WorldUnit
{
	public override string ClassName => "HomeStrollRole";

	public int RoleId { get; private set; }

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
	}

	public override void GenAOIObjectData()
	{
		base.GenAOIObjectData();
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		base.OnAOIItemGoOutOfRange(aoiItem);
	}
}
