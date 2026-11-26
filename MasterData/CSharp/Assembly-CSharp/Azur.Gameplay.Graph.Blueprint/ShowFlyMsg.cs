using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Name("显示飘字", 0)]
[Category("世界/通用/UI")]
[Description("显示飘字")]
public class ShowFlyMsg : WorldFlowNode
{
	public enum EFlyMsgShowTimeType
	{
		Default,
		SpecificTime
	}

	[Name("显示时间模式", 0)]
	public EFlyMsgShowTimeType showTimeType;

	private FlowOutput _out;

	private ValueInput<string> _message;

	private ValueInput<bool> _isWordsKey;

	private ValueInput<float> m_SpecificTime;

	private ValueInput<bool> m_IsBattleMsg;

	private string m_Text = "";

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnCast);
		_message = AddValueInput<string>("message");
		_isWordsKey = AddValueInput<bool>("isWordsKey");
		m_IsBattleMsg = AddValueInput<bool>("是否在战斗中显示");
		_out = AddFlowOutput("Out");
		if (showTimeType == EFlyMsgShowTimeType.SpecificTime)
		{
			m_SpecificTime = AddValueInput<float>("指定显示时间");
		}
	}

	protected override void OnStart()
	{
		if (!string.IsNullOrEmpty(_message.value))
		{
			m_Text = TDWordsTable.Get(_message.value);
		}
	}

	private void OnCast(Flow f)
	{
		float num = 1f;
		if (showTimeType == EFlyMsgShowTimeType.SpecificTime)
		{
			num = m_SpecificTime?.value ?? 1f;
		}
		ValueInput<bool> isBattleMsg = m_IsBattleMsg;
		if (isBattleMsg != null && isBattleMsg.value)
		{
			if (_isWordsKey.value)
			{
				AzurWorld.FlymsgManager.EnqueueBattle(m_Text, (int)(num * 1000f));
			}
			else
			{
				MJLog.LogError("目前战斗飘字必须是words key:{0}", _message.value ?? "", ELogModule.Playable);
			}
		}
		else
		{
			WorldAdapter.ShowFlyMsg(_message.value ?? "", _isWordsKey.value, null, num);
		}
		_out.Call(f);
	}
}
