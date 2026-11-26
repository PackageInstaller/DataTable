using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleHomeProperty : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleHomeProperty";
	}

	public void SetRanchBlock(int blockId)
	{
		scriptObject.DoAction("setRanchBlock", blockId);
	}

	public void SetCropBuild(uint buildGuid)
	{
		scriptObject.DoAction("setCropBuild", buildGuid);
	}

	public void SetCollection(uint collectionId)
	{
		scriptObject.DoAction("setCollection", collectionId);
	}

	public void SetProduct(uint guid)
	{
		scriptObject.DoAction("setProduct", guid);
	}

	public void ClosePropertyTips()
	{
		scriptObject.DoAction("closePropertyTips");
	}
}
