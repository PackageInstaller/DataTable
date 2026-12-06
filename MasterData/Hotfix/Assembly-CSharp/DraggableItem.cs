using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class DraggableItem : MonoBehaviour
{
	public RectTransform DragButton;

	private float LJCADCMHBHH = 0.3f;

	public float MoveTweenTime = 0.1f;

	public bool IsDraggable = true;

	[CompilerGenerated]
	private RectTransform IGMOOJEBKMB__BackingField;

	[CompilerGenerated]
	private bool EFDNHAJLCML__BackingField;

	private float AMOICFKDKAP;

	private float HAENBBJNFBG;

	private Action<DraggableItem> JPEJNCNKPKN;

	private Action<DraggableItem> AMHGKINNKHO;

	private Vector3 PAEKIIOAMHO;

	private Vector3 DBKKOHPFFGI;

	private bool GJGBFCOAENJ;

	public RectTransform MJNHLHOIFMD
	{
		[CompilerGenerated]
		get
		{
			return IGMOOJEBKMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGMOOJEBKMB__BackingField = value;
		}
	}

	public bool IFAEGHIGJOI
	{
		[CompilerGenerated]
		get
		{
			return EFDNHAJLCML__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EFDNHAJLCML__BackingField = value;
		}
	}

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	private void LPGHBBNLIFA()
	{
		MJNHLHOIFMD = GetComponent<RectTransform>();
		if (DragButton == null)
		{
			Debug.LogError("未设置DragButton");
			return;
		}
		DragTrigger dragTrigger = DragButton.GetComponent<DragTrigger>();
		if (dragTrigger == null)
		{
			dragTrigger = DragButton.gameObject.AddComponent<DragTrigger>();
		}
		dragTrigger.onPointerDown = JCFOHGPFPIK;
		dragTrigger.onPointerUp = NLKENMHHMMI;
	}

	private unsafe void OnApplicationPause(bool KCILNKKMMAA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(short*)(nint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		/*Error near IL_0012: Read out of bounds.*/;
	}

	public void IKFEKJOELCN(Vector2 PLBJLNMMDCI)
	{
		MJNHLHOIFMD.anchoredPosition = PLBJLNMMDCI;
	}

	private void JCFOHGPFPIK()
	{
		if (enabled)
		{
			GJGBFCOAENJ = false;
			AMOICFKDKAP = LJCADCMHBHH;
		}
	}

	private void Update()
	{
		if (HAENBBJNFBG > 0f)
		{
			HAENBBJNFBG -= Time.deltaTime;
			if (HAENBBJNFBG <= 0f)
			{
				IFAEGHIGJOI = false;
				HAENBBJNFBG = 0f;
			}
			else
			{
				IFAEGHIGJOI = true;
			}
			transform.localPosition = Vector3.Lerp(PAEKIIOAMHO, DBKKOHPFFGI, 1f - HAENBBJNFBG / MoveTweenTime);
		}
		if (IsDraggable && AMOICFKDKAP > 0f)
		{
			AMOICFKDKAP -= Time.deltaTime;
			if (AMOICFKDKAP <= 0f)
			{
				GJGBFCOAENJ = true;
				JPEJNCNKPKN?.Invoke(this);
			}
		}
	}

	public void JPDNDGKMNAF(Action<DraggableItem> LFHHOFIHNNE, Action<DraggableItem> KJGAILHNPNC)
	{
		JPEJNCNKPKN = LFHHOFIHNNE;
		AMHGKINNKHO = KJGAILHNPNC;
	}

	public void PDPOEGBNICF(Vector2 PLBJLNMMDCI)
	{
		HAENBBJNFBG = MoveTweenTime;
		PAEKIIOAMHO = transform.localPosition;
		DBKKOHPFFGI = PLBJLNMMDCI;
	}

	private unsafe void OnApplicationFocus(bool FACMABGMPMI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(short*)(nint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		/*Error near IL_0012: Read out of bounds.*/;
	}

	private void NLKENMHHMMI()
	{
		if (enabled)
		{
			AMOICFKDKAP = 0f;
			if (GJGBFCOAENJ)
			{
				AMHGKINNKHO?.Invoke(this);
			}
		}
	}
}
