using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ActivityCampMemoryUIController : UIControllerBase
{
	public List<ActivityCampMemoryItemUIController> m_itemCtrls = new List<ActivityCampMemoryItemUIController>();

	[AutoBind("./Root/Detail/FanGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fanGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBGButton;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_reviewGroup1;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewGroup2;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewGroup3;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewGroup4;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewGroup5;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup6", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewGroup6;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup7", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewGroup7;

	[AutoBind("./Root/Detail/FanGroup/ReviewGroup8", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewGroup8;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_fanGroup, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		KeyValuePair<int, ConfigDataActivityCampDreamShowOperation> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataActivityCampDreamShowOperation().FirstOrDefault();
		if (keyValuePair.Value == null)
		{
			Debug.LogError("in ActivityCampMemoryUIController, get conf error !");
			return;
		}
		for (int i = 0; i < m_itemCtrls.Count && i < keyValuePair.Value.OperationIDs.Count; i++)
		{
			ActivityCampMemoryItemUIController activityCampMemoryItemUIController = m_itemCtrls.get_Item(i);
			ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(keyValuePair.Value.OperationIDs.get_Item(i));
			activityCampMemoryItemUIController.ShowView(configDataActivityOperationInCamp);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonUIStateController[] array = new CommonUIStateController[8] { m_reviewGroup1, m_reviewGroup2, m_reviewGroup3, m_reviewGroup4, m_reviewGroup5, m_reviewGroup6, m_reviewGroup7, m_reviewGroup8 };
		for (int i = 0; i < array.Length; i++)
		{
			ActivityCampMemoryItemUIController activityCampMemoryItemUIController = GameObjectUtility.AddControllerToGameObject<ActivityCampMemoryItemUIController>(array[i].gameObject);
			activityCampMemoryItemUIController.EventOnReviewCb = OnReviewCb;
			m_itemCtrls.Add(activityCampMemoryItemUIController);
		}
	}

	private void OnReviewCb(ActivityCampMemoryItemUIController p1)
	{
		DialogUITask.StartDialogUITask(p1.OperationInCamp.DialogueID);
	}
}
