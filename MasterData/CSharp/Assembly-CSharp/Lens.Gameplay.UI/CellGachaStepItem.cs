using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGachaStepItem : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string BTN_GET = "btn_get";

	private const string BTN_TIP = "btn_tip";

	private const string GO_GET = "go_get";

	private const string TXT_NUM = "txt_num";

	private const string TXT_STEP = "txt_step";

	private const string GO_CAN_GET = "go_canGet";

	private const string GO_IMPORTANT = "go_important";

	private const string IMG_ICON_GRAY = "img_iconGray";

	private LImageBinderWrap<string> m_imgIcon;

	private LButtonBinderWrap<UnityAction> m_btnGet;

	private LButtonBinderWrap<UnityAction> m_btnTip;

	private GameObjectBinderWrapBool m_goGet;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtStep;

	private GameObjectBinderWrapBool m_goCanGet;

	private GameObjectBinderWrapBool m_goImportant;

	private LImageBinderWrap<string> m_imgIconGray;

	private TDGachaStep tdStep;

	private GachaPoolInfo gachaPool;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_btnGet = new LButtonBinderWrap<UnityAction>("btn_get", bind);
		m_btnTip = new LButtonBinderWrap<UnityAction>("btn_tip", bind);
		m_goGet = new GameObjectBinderWrapBool("go_get", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_txtStep = new LTextMeshProUGUIBinderWrap<string>("txt_step", bind);
		m_goCanGet = new GameObjectBinderWrapBool("go_canGet", bind);
		m_goImportant = new GameObjectBinderWrapBool("go_important", bind);
		m_imgIconGray = new LImageBinderWrap<string>("img_iconGray", bind);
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

	public void SetData(TDGachaStep data, GachaPoolInfo poolInfo)
	{
		tdStep = data;
		gachaPool = poolInfo;
		string[] array = data.reward.Split("#");
		string s = array[0];
		string s2 = array[1];
		string text = array[2];
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(int.Parse(s), int.Parse(s2));
		m_txtNum.Value = text.ToString();
		m_txtStep.Value = data.stepCount.ToString();
		m_imgIcon.Value = itemConfig.icon;
		m_imgIconGray.Value = itemConfig.icon;
		bool value = poolInfo.gachaPool.receivedStageCount >= data.stepCount;
		m_goGet.Value = value;
		m_goCanGet.Value = data.stepCount > poolInfo.gachaPool.receivedStageCount && data.stepCount <= poolInfo.gachaPool.poolDrawCount;
		m_goImportant.Value = data.keyStage == 1;
	}

	private void OnClickGet()
	{
		AzurWorld.GachaMgr.ReqGachaStep((int)gachaPool.gachaPool.poolId);
	}

	private void OnClickTip()
	{
		string[] array = tdStep.reward.Split("#");
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", int.Parse(array[0]), int.Parse(array[1]));
	}

	public override void OnClose()
	{
	}
}
