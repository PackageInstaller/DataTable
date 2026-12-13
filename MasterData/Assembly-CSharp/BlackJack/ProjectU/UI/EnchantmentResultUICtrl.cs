using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantmentResultUICtrl : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController muiStateCtrl;

	[AutoBind("./InfoScrollView/Viewport/Content/2PreopertyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text mProp2SuitText;

	[AutoBind("./InfoScrollView/Viewport/Content/4PreopertyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text mProp4SuitText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(CharacterEquipInfo _1)
	{
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024JhD<InstanceBagItem>(_1.ScrollInstanceId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
		if (configDataEnchantmentScrollInfo == null)
		{
			muiStateCtrl.SetToUIStateExtra("Undo");
		}
	}

	public void ShowNext(CharacterEquipInfo _1, BagItem _1)
	{
		if (_1 == null)
		{
			muiStateCtrl.SetToUIStateExtra("Undo");
		}
		else if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId) == null)
		{
			muiStateCtrl.SetToUIStateExtra("Undo");
		}
	}
}
