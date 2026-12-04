using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class VFXBindingChaineEffect : VFXBase
{
	private Transform StartPointTrans;

	private Transform EndPointTrans;

	private float Width;

	private Vector3 StartPoint = Vector3.zero;

	private Vector3 EndPoint = Vector3.zero;

	private bool IsDirty;

	private bool InitEanbled;

	[SerializeField]
	public List<LineRenderer> ChildRenderList;

	private void Start()
	{
		LineRenderer[] componentsInChildren = GetComponentsInChildren<LineRenderer>();
		ChildRenderList.AddRange(componentsInChildren);
	}

	public override void OnDespawn()
	{
		InitEanbled = false;
		StartPointTrans = null;
		EndPointTrans = null;
		StartPoint = Vector3.zero;
		EndPoint = Vector3.zero;
		IsDirty = false;
		base.OnDespawn();
	}

	public void SetStartPointAndEndPoint(Transform startPointTrans, Transform endPointTrans)
	{
		StartPointTrans = startPointTrans;
		EndPointTrans = endPointTrans;
		RefreshEffect();
		InitEanbled = true;
	}

	public void SetWidth(float width)
	{
		Width = width;
		RefreshEffect();
	}

	public void RefreshEffect()
	{
		IsDirty = false;
		if (StartPointTrans != null)
		{
			StartPoint = StartPointTrans.position;
		}
		if (EndPointTrans != null)
		{
			EndPoint = EndPointTrans.position;
		}
		for (int i = 0; i < ChildRenderList.Count; i++)
		{
			LineRenderer lineRenderer = ChildRenderList.get_Item(i);
			lineRenderer.SetPosition(0, StartPoint);
			lineRenderer.SetPosition(1, EndPoint);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (VFXIsActive && gameObject.activeInHierarchy && InitEanbled)
		{
			RefreshEffect();
		}
	}
}
