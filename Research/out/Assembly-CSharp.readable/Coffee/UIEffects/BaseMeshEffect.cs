using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[RequireComponent(typeof(Graphic))]
[RequireComponent(typeof(RectTransform))]
[ExecuteInEditMode]
public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
{
	private RectTransform _rectTransform;

	private Graphic _graphic;

	private GraphicConnector _connector;

	internal readonly List<UISyncEffect> syncEffects = new List<UISyncEffect>(0);

	protected GraphicConnector connector => _connector ?? (_connector = GraphicConnector.FindConnector(graphic));

	public Graphic graphic
	{
		get
		{
			if (!_graphic)
			{
				return _graphic = GetComponent<Graphic>();
			}
			return _graphic;
		}
	}

	protected RectTransform rectTransform
	{
		get
		{
			if (!_rectTransform)
			{
				return _rectTransform = GetComponent<RectTransform>();
			}
			return _rectTransform;
		}
	}

	public virtual void ModifyMesh(Mesh p1)
	{
	}

	public virtual void ModifyMesh(VertexHelper p1)
	{
		ModifyMesh(p1, graphic);
	}

	public virtual void ModifyMesh(VertexHelper p1, Graphic p2)
	{
	}

	protected virtual void SetVerticesDirty()
	{
		connector.SetVerticesDirty(graphic);
		foreach (UISyncEffect syncEffect in syncEffects)
		{
			syncEffect.SetVerticesDirty();
		}
	}

	protected override void OnEnable()
	{
		connector.OnEnable(graphic);
		SetVerticesDirty();
	}

	protected override void OnDisable()
	{
		connector.OnDisable(graphic);
		SetVerticesDirty();
	}

	protected virtual void SetEffectParamsDirty()
	{
		if (isActiveAndEnabled)
		{
			SetVerticesDirty();
		}
	}

	protected override void OnDidApplyAnimationProperties()
	{
		if (isActiveAndEnabled)
		{
			SetEffectParamsDirty();
		}
	}
}
