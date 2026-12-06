using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

[ExecuteInEditMode]
public class CustomLive2dRenderController : MonoBehaviour, CAKKIBNOMFF
{
	[SerializeField]
	[HideInInspector]
	public float Opacity = 1f;

	[SerializeField]
	[HideInInspector]
	private float _lastOpacity;

	[SerializeField]
	[HideInInspector]
	private BPMNBNLGEMC _sortingMode;

	[HideInInspector]
	[SerializeField]
	private int _sortingOrder;

	[SerializeField]
	public Camera CameraToFace;

	[SerializeField]
	[HideInInspector]
	private UnityEngine.Object _drawOrderHandler;

	[SerializeField]
	[HideInInspector]
	public float _depthOffset = 1E-05f;

	[NonSerialized]
	private CustomLive2dRender[] BKALDFGNOGO;

	[CompilerGenerated]
	private readonly bool EMKALNECDBI__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private float LBDANIHPLNF
	{
		get
		{
			return _lastOpacity;
		}
		set
		{
			_lastOpacity = value;
		}
	}

	public BPMNBNLGEMC NOFLGMNDGJN
	{
		get
		{
			return _sortingMode;
		}
		set
		{
			if (value != _sortingMode)
			{
				_sortingMode = value;
				CustomLive2dRender[] array = KOGDDPLFAPL;
				for (int i = 0; i < array.Length; i++)
				{
				}
			}
		}
	}

	public int GGGMNGFNPJH
	{
		get
		{
			return _sortingOrder;
		}
		set
		{
			if (value != _sortingOrder)
			{
				_sortingOrder = value;
				_ = KOGDDPLFAPL;
			}
		}
	}

	public float ELAHPNLBCDO
	{
		get
		{
			return _depthOffset;
		}
		set
		{
			if (!(Mathf.Abs(value - _depthOffset) < Mathf.Epsilon))
			{
				_depthOffset = value;
				CustomLive2dRender[] array = KOGDDPLFAPL;
				for (int i = 0; i < array.Length; i++)
				{
				}
			}
		}
	}

	public CustomLive2dRender[] KOGDDPLFAPL
	{
		get
		{
			_ = BKALDFGNOGO;
			return BKALDFGNOGO;
		}
		private set
		{
			BKALDFGNOGO = value;
		}
	}

	public int FHLFFMNNOAP => EBAALPIFLFI.GGCOBPCFMFI;

	public bool CHNIADMGAJM
	{
		[CompilerGenerated]
		get
		{
			return EMKALNECDBI__BackingField;
		}
	}

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public void IFEOEGOLKAI()
	{
		if (enabled)
		{
			HCOGBNKDBMC();
			_ = CameraToFace == null;
		}
	}

	private void OnDisable()
	{
	}

	private void HCOGBNKDBMC()
	{
		if (Mathf.Abs(Opacity - LBDANIHPLNF) < Mathf.Epsilon)
		{
			return;
		}
		Opacity = Mathf.Clamp(Opacity, 0f, 1f);
		LBDANIHPLNF = Opacity;
		if (Opacity > 1f - Mathf.Epsilon)
		{
			CustomLive2dRender[] array = KOGDDPLFAPL;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LNNEPMEBDJG(Opacity);
			}
		}
	}

	private void Start()
	{
		PFPLDNCNEGB = GetComponent<CustomLive2dUpdateController>() != null;
	}

	private void FLIDOFCBNOA()
	{
		CustomLive2dRender[] array = KOGDDPLFAPL;
		if (array == null || array.Length == 0)
		{
			array = (KOGDDPLFAPL = GetComponentsInChildren<CustomLive2dRender>());
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i].AODPJCLNLKF();
		}
	}

	private void OnEnable()
	{
		FLIDOFCBNOA();
	}
}
