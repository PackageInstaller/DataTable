using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class PhotoEntityData : WorldEntityData
{
	public bool isSituation;

	public TDPet petConfig;

	public EUIEntityEntranceType entityEntranceType;

	public int SpecialParam { get; private set; }

	public bool flashParam { get; private set; }

	public int SkinId { get; private set; }

	public int StarColorId { get; private set; }

	public void SetSpecialParam(int specialParam)
	{
		SpecialParam = specialParam;
	}

	public void SetFlashParam(bool flashParam)
	{
		this.flashParam = flashParam;
	}

	public void SetSkinId(int skinId)
	{
		SkinId = skinId;
	}

	public void SetStarColorId(int starColorId)
	{
		StarColorId = starColorId;
	}

	public override void OnReset()
	{
		base.OnReset();
		SpecialParam = 0;
		flashParam = false;
		SkinId = 0;
		StarColorId = 0;
	}
}
