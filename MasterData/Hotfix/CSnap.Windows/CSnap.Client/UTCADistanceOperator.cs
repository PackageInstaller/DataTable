using CSnap.Gameplay;
using Entitas;

namespace CSnap.Client;

public class UTCADistanceOperator : IUTCAMonoOperator<UTCAShowDistanceParam>, IUTCAMonoOperatorBase, IResetable
{
	public UITextMeshPro Text;

	public void Init()
	{
	}

	public void OperateMono(UTCAShowDistanceParam param)
	{
		Text.text = IntToStringCache.ToStringCached((int)param.distance);
	}

	public void Dispose()
	{
		Text.text = "";
		Text = null;
	}

	public void Reset()
	{
	}
}
