using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class TrigMCSpeechBubbleEnd : BaseNonLevelServiceTrigger
{
	private int _bubbleGroupCid;

	protected override void OnInit()
	{
		base.OnInit();
		if (_configParams.Count != 1)
		{
			LogGame.LogError("气泡结束触发参数错误，参数1是bubbleGroupCid。实际参数：" + string.Join(',', _configParams));
		}
		else
		{
			_bubbleGroupCid = _configParams.get_Item(0);
		}
	}

	public override bool OnTrigger(object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		return _bubbleGroupCid == dynamicValueTypePram.param1;
	}

	protected override void OnPoolReset()
	{
		_bubbleGroupCid = 0;
	}
}
