using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Activity : UIBaseData
{
	public int operationEventID { get; set; }

	public UD_Activity Sync(int operationEventID)
	{
		this.operationEventID = operationEventID;
		return this;
	}

	public void Clear()
	{
		operationEventID = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_Activity NewFromPool()
	{
		return ClassPool<UD_Activity>.Get();
	}
}
