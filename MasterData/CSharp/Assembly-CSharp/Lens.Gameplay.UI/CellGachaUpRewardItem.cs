using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGachaUpRewardItem : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_NUM = "txt_num";

	private const string BTN_TIP = "btn_tip";

	private const string BTN_GET = "btn_get";

	private const string GO_CAN_GET = "go_canGet";

	private const string GO_GET = "go_get";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LButtonBinderWrap<UnityAction> m_btnTip;

	private LButtonBinderWrap<UnityAction> m_btnGet;

	private GameObjectBinderWrapBool m_goCanGet;

	private GameObjectBinderWrapBool m_goGet;

	private TDGachaUpReward tDGachaUpReward;

	private GachaPoolInfo gachaPool;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_btnTip = new LButtonBinderWrap<UnityAction>("btn_tip", bind);
		m_btnGet = new LButtonBinderWrap<UnityAction>("btn_get", bind);
		m_goCanGet = new GameObjectBinderWrapBool("go_canGet", bind);
		m_goGet = new GameObjectBinderWrapBool("go_get", bind);
	}

	public override void Created()
	{
		m_btnGet.Add = OnClickGet;
		m_btnTip.Add = OnClickTip;
	}

	public override void Destroy()
	{
		base.Destroy();
		m_btnGet.Remove = OnClickGet;
		m_btnTip.Remove = OnClickTip;
	}

	public void SetData(TDGachaUpReward data, GachaPoolInfo poolInfo)
	{
		tDGachaUpReward = data;
		gachaPool = poolInfo;
		string[] array = data.reward.Split("#");
		string s = array[0];
		string s2 = array[1];
		string text = array[2];
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(int.Parse(s), int.Parse(s2));
		m_txtNum.Value = text.ToString();
		m_imgIcon.Value = itemConfig.icon;
		m_goGet.Value = poolInfo.gachaPool.receivedUpCount >= data.upCount;
		m_goCanGet.Value = data.upCount > poolInfo.gachaPool.receivedUpCount && data.upCount <= poolInfo.gachaPool.drawUpHeroCount;
	}

	private void OnClickGet()
	{
		AzurWorld.GachaMgr.ReqGachaUp((int)gachaPool.gachaPool.poolId);
	}

	private void OnClickTip()
	{
		string[] array = tDGachaUpReward.reward.Split("#");
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", int.Parse(array[0]), int.Parse(array[1]));
	}
}
