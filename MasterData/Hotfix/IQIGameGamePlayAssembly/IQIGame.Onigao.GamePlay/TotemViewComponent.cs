using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class TotemViewComponent : TComponent
{
	private TotemView _totem;

	private string _effectName;

	private uint _effectID;

	private bool _active;

	public GameObject gameObject { get; private set; }

	public bool active
	{
		get
		{
			return _active;
		}
		set
		{
			_active = value;
			if ((bool)gameObject)
			{
				gameObject.SetActive(_active);
			}
		}
	}

	protected override void OnDispose()
	{
		if (_effectID != 0)
		{
			_totem.GetComponent<EffectComponent>(ETComponentType.EffectComponent)?.RemoveEffect(_effectID);
		}
		BattleClientUtil.SafeDestroy(gameObject);
		gameObject = null;
	}

	public override void OnCreate(TEntity entity)
	{
		_totem = entity as TotemView;
	}

	public void Initialize(string effectName)
	{
		_effectName = effectName;
	}

	public void InitializeView()
	{
		if (!gameObject)
		{
			gameObject = new GameObject("Totem");
		}
		gameObject.transform.position = _totem.pos.ToVector3XZ();
		EffectComponent component = _totem.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
		string roleEffectPath = component.GetRoleEffectPath(_effectName);
		BattleViewBindPointComponent component2 = _totem.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		EffectInitParam rInitParam = new EffectInitParam(roleEffectPath, component2.GetBindPoint(0), Vector3.zero, Quaternion.identity, null, 1f, isLoop: true);
		_effectID = component.AddEffect(rInitParam);
	}
}
