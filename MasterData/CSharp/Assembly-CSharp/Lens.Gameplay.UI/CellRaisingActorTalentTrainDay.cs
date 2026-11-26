using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellRaisingActorTalentTrainDay : UIModule
{
	protected const string BTN_TALENT = "btn_talent";

	protected const string TXT_NAME = "txt_name";

	protected const string GO_COUNTS = "go_counts";

	protected const string GO_TIME = "go_time";

	protected const string TXT_LEFT = "txt_left";

	protected const string IMG_FILL_LEFT_TIME = "img_fillLeftTime";

	protected const string GO_LEFT_TIME = "go_leftTime";

	protected const string RIGHT_ROOT = "rightRoot";

	protected LButtonBinderWrap<UnityAction> m_btnTalent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goCounts;

	protected GameObjectBinderWrapBool m_goTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLeft;

	protected LImageBinderWrapFloat m_imgFillLeftTime;

	protected GameObjectBinderWrapBool m_goLeftTime;

	protected GameObjectBinderWrapBool m_rightRoot;

	protected const string HIGH_LIGHT_CTRL = "highLightCtrl";

	protected LStatusCtrl m_highLightCtrl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_highLightCtrl = bind.GetComponent<LStatusCtrl>("highLightCtrl");
		m_btnTalent = new LButtonBinderWrap<UnityAction>("btn_talent", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goCounts = new GameObjectBinderWrapBool("go_counts", bind);
		m_goTime = new GameObjectBinderWrapBool("go_time", bind);
		m_txtLeft = new LTextMeshProUGUIBinderWrap<string>("txt_left", bind);
		m_imgFillLeftTime = new LImageBinderWrapFloat("img_fillLeftTime", bind);
		m_goLeftTime = new GameObjectBinderWrapBool("go_leftTime", bind);
		m_rightRoot = new GameObjectBinderWrapBool("rightRoot", bind);
	}

	public override void Created()
	{
		m_highLightCtrl.Bind(bind);
		m_btnTalent.Add = BtnClickHandle_Talent;
	}

	public void Init(int talentId, int index)
	{
		TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(talentId);
		if (data == null)
		{
			MJLog.LogError("未获取到天赋特性配置,ID:{0}", talentId);
			return;
		}
		m_txtName.Value = data.statusName.value;
		if (AzurWorld.scenarioManager.RuntimeData.TryGetGrowUpStatus(talentId, out var growUpStatus))
		{
			if (data.duration > 0 && data.duration < 99)
			{
				m_txtLeft.Value = (data.duration - growUpStatus.curDurationTime).ToString();
				m_goLeftTime.Value = true;
				m_goCounts.Value = false;
				m_goTime.Value = true;
				m_rightRoot.Value = true;
			}
			else if (data.charge > 0)
			{
				m_txtLeft.Value = (data.charge - growUpStatus.curEnableTime).ToString();
				m_goLeftTime.Value = true;
				m_goCounts.Value = true;
				m_goTime.Value = false;
				m_rightRoot.Value = true;
			}
			else
			{
				m_rightRoot.Value = false;
			}
		}
	}

	private void BtnClickHandle_Talent()
	{
	}
}
