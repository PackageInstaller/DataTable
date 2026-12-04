namespace CSnap.Client;

public class InGameTipsSignal : ASignal<E_INGAME_TIPS_TYPE, BroadcastParamData>
{
	public void Dispatch(E_INGAME_TIPS_TYPE type)
	{
		base.Dispatch(type, default(BroadcastParamData));
	}

	public new void Dispatch(E_INGAME_TIPS_TYPE type, BroadcastParamData data)
	{
		base.Dispatch(type, data);
	}
}
