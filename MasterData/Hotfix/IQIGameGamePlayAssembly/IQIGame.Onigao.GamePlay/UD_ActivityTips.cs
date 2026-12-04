using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_ActivityTips : UIBaseData
{
	public string msg { get; set; }

	public UD_ActivityTips Sync(string msg)
	{
		this.msg = msg;
		return this;
	}

	public void Clear()
	{
		msg = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_ActivityTips NewFromPool()
	{
		return ClassPool<UD_ActivityTips>.Get();
	}
}
