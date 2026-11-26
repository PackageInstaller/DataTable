using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("玩法失败tips弹窗", 0)]
[Category("世界/玩法")]
[Description("显示玩法失败提示弹窗，确认按钮触发重新开始")]
public class PlayableFailedTipNode : BasePlayableObjNode
{
	[Name("标题文本Key", 0)]
	public BBParameter<string> titleKey = new BBParameter<string>
	{
		value = "ui_challenge_retry_defeat_title"
	};

	[Name("内容文本Key", 0)]
	public BBParameter<string> contentKey = new BBParameter<string>
	{
		value = "ui_challenge_retry_defeat_des"
	};

	[Name("确认按钮文本Key", 0)]
	public BBParameter<string> confirmKey = new BBParameter<string>
	{
		value = "ui_challenge_retry_defeat_btn"
	};

	[Name("取消按钮文本Key", 0)]
	public BBParameter<string> cancelKey = new BBParameter<string>
	{
		value = "ui_worldgame_riderunner_retry_cancel"
	};

	private FlowOutput m_Output;

	private FlowOutput m_OnClosed;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Output = AddFlowOutput("Out");
		m_OnClosed = AddFlowOutput("弹窗关闭时");
	}

	private void OnInput(Flow f)
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue(titleKey.value);
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(contentKey.value);
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue(confirmKey.value);
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue(cancelKey.value);
		pageCommonTipParams.hideCancel = false;
		pageCommonTipParams.confirmCallback = SendPlayableResetPosition;
		pageCommonTipParams.pageClosedCallback = () =>
		{
			m_OnClosed.Call(f);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
		m_Output.Call(f);
	}

	private void SendPlayableResetPosition()
	{
		if (Playable == null)
		{
			MJLog.LogError("[PlayableTransportToObject] PlayableUnit not found", ELogModule.Playable);
			return;
		}
		IPlayableObject playableObject = GetPlayableObject();
		if (playableObject == null)
		{
			MJLog.LogError("[PlayableTransportToObject] Sub object not found", ELogModule.Playable);
		}
		else
		{
			StoreManager.GetStore<PlayableStore>().SendPlayableResetPosition(Playable.id, playableObject.id);
		}
	}
}
