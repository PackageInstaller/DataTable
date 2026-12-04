using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class TotemView : UnitView, IUnit, IFormulaObject
{
	public UnitView summonerUnit;

	IUnit IUnit.summoner => summonerUnit;

	public override UniTask InitializeView()
	{
		GetComponent<TotemViewComponent>(ETComponentType.TotemViewComponent).InitializeView();
		disposed = false;
		return UniTask.CompletedTask;
	}

	public override AttributeProperty GetAttr()
	{
		return summonerUnit?.GetAttr();
	}

	public override T GetCustomProperty<T>(ECustomProperty propertyType)
	{
		if (summonerUnit == null)
		{
			return default;
		}
		return summonerUnit.GetCustomProperty<T>(propertyType);
	}

	public override LVector2 GetPos()
	{
		TotemViewComponent component = GetComponent<TotemViewComponent>(ETComponentType.TotemViewComponent);
		if (!(component?.gameObject != null))
		{
			return pos;
		}
		return component.gameObject.transform.position.ToLVector2XZ();
	}
}
