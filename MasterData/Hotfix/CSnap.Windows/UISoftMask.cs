using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[ExecuteAlways]
public class UISoftMask : UIBehaviour
{
	[SerializeField]
	private Texture2D mask;

	[SerializeField]
	private bool multiplyRChannel;

	public Material mat;

	private Material baseMat;

	private RectTransform maskTransform;

	private Transform[] childrenTrans;

	private UISoftMaskable maskableComp;

	[NonSerialized]
	private Graphic m_Graphic;

	private Canvas _canvasCache;

	private bool _isUpdateMat;

	public Graphic graphic => m_Graphic ?? (m_Graphic = GetComponent<Graphic>());

	protected override void OnEnable()
	{
		maskTransform = GetComponent<RectTransform>();
		baseMat = graphic.material;
		CreateMaskableMat();
		UpdateChildren();
		base.OnEnable();
	}

	private void CreateMaskableMat()
	{
		mat = new Material(baseMat)
		{
			shader = Shader.Find("UI/UISoftMask"),
			hideFlags = HideFlags.HideAndDontSave
		};
		UpdateMaskMatEditorProperties();
		UpdateMat();
	}

	private void SetChildrenMaskable(Transform[] transforms, Material mat)
	{
		if (transforms == null)
		{
			return;
		}
		foreach (Transform transform in transforms)
		{
			if (transform != GetComponent<Transform>() && (transform.TryGetComponent<Image>(out var _) || transform.TryGetComponent<RawImage>(out var _)))
			{
				if (!transform.gameObject.TryGetComponent<UISoftMaskable>(out maskableComp))
				{
					maskableComp = transform.gameObject.AddComponent<UISoftMaskable>();
				}
				if (maskableComp != null)
				{
					maskableComp.maskable = mat;
					maskableComp.isMaskEnabled = true;
				}
			}
		}
	}

	private Canvas NearestEnabledCanvas()
	{
		Canvas[] componentsInParent = GetComponentsInParent<Canvas>(includeInactive: false);
		for (int i = 0; i < componentsInParent.Length; i++)
		{
			if (componentsInParent[i].isActiveAndEnabled)
			{
				return componentsInParent[i];
			}
		}
		return null;
	}

	private Matrix4x4 WorldToMask(Canvas canvas, ref bool isValid)
	{
		if (maskTransform == null)
		{
			isValid = false;
			return Matrix4x4.identity;
		}
		Canvas canvas2 = NearestEnabledCanvas();
		if (canvas2 == null || canvas2.rootCanvas == null)
		{
			isValid = false;
			return Matrix4x4.identity;
		}
		_canvasCache = canvas2;
		isValid = true;
		return maskTransform.worldToLocalMatrix * canvas2.rootCanvas.transform.localToWorldMatrix;
	}

	public Vector4 ToVector(Rect r)
	{
		return new Vector4(r.xMin, r.yMin, r.xMax, r.yMax);
	}

	protected override void OnCanvasHierarchyChanged()
	{
		if (mat != null)
		{
			UpdateChildren();
		}
		base.OnCanvasHierarchyChanged();
	}

	private void OnTransformChildrenChanged()
	{
		if (mat != null)
		{
			UpdateChildren();
		}
	}

	private void Update()
	{
		if (maskTransform.hasChanged && mat != null)
		{
			UpdateMat();
			maskTransform.hasChanged = false;
		}
	}

	public void UpdateChildren()
	{
		UpdateChildrenList();
		SetChildrenMaskable(childrenTrans, mat);
	}

	public void UpdateChildMaskable(Transform trans)
	{
		if (trans.TryGetComponent<Image>(out var _))
		{
			if (!trans.gameObject.TryGetComponent<UISoftMaskable>(out maskableComp))
			{
				maskableComp = trans.gameObject.AddComponent<UISoftMaskable>();
			}
			if (maskableComp != null)
			{
				maskableComp.maskable = mat;
				maskableComp.isMaskEnabled = true;
			}
		}
	}

	public void UpdateChildrenMaskable(Transform[] transforms)
	{
		if (transforms == null)
		{
			return;
		}
		foreach (Transform transform in transforms)
		{
			if (transform.TryGetComponent<Image>(out var _))
			{
				if (!transform.gameObject.TryGetComponent<UISoftMaskable>(out maskableComp))
				{
					maskableComp = transform.gameObject.AddComponent<UISoftMaskable>();
				}
				if (maskableComp != null)
				{
					maskableComp.maskable = mat;
					maskableComp.isMaskEnabled = true;
				}
			}
		}
	}

	private void UpdateChildrenList()
	{
		childrenTrans = GetComponentsInChildren<Transform>();
	}

	public void UpdateMaskMatEditorProperties()
	{
		if (multiplyRChannel)
		{
			mat.SetFloat("_UseRChannel", 0f);
		}
		else
		{
			mat.SetFloat("_UseRChannel", 1f);
		}
		mat.SetTexture("_Mask", mask);
	}

	private void UpdateMat()
	{
		mat.SetMatrix("_SoftMask_WorldToMask", WorldToMask(_canvasCache, ref _isUpdateMat));
		if (_isUpdateMat)
		{
			Vector4 value = ToVector(maskTransform.rect);
			mat.SetVector("_SoftMask_Rect", value);
			mat.SetVector("_SoftMask_UVRect", new Vector4(0f, 0f, 1f, 1f));
		}
	}

	protected override void OnDisable()
	{
		maskTransform = null;
		baseMat = null;
		if (childrenTrans != null)
		{
			Transform[] array = childrenTrans;
			foreach (Transform transform in array)
			{
				if (transform != GetComponent<Transform>())
				{
					UISoftMaskable component = null;
					if (transform.gameObject.TryGetComponent<UISoftMaskable>(out component))
					{
						UnityEngine.Object.DestroyImmediate(component);
					}
				}
			}
		}
		_canvasCache = null;
		childrenTrans = null;
		UnityEngine.Object.DestroyImmediate(mat);
		base.OnDisable();
	}
}
