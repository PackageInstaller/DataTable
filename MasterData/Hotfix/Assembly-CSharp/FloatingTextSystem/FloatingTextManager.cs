using System.Runtime.CompilerServices;
using UnityEngine;

namespace FloatingTextSystem;

public class FloatingTextManager : MonoBehaviour
{
	[CompilerGenerated]
	private static FloatingTextManager DHBKPJJECND__BackingField;

	[SerializeField]
	private FloatingTextConfig m_Config;

	[SerializeField]
	private Canvas m_Canvas;

	[SerializeField]
	private Camera m_WorldCamera;

	[SerializeField]
	private RectTransform m_Root;

	[SerializeField]
	private FloatingTextView m_ViewPrefab;

	public static FloatingTextManager IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public bool EAAJJGEMLMA(CNDMOGMHCOI PAPJDGEPNMB, bool HKEFFPBCFLD, bool PCLIMCJOOKL, out FloatingTextPreset AIHIBIFENJL, out FloatingTextEmitter LJOMPOBEGII)
	{
		AIHIBIFENJL = null;
		LJOMPOBEGII = null;
		if (m_Config != null)
		{
			return m_Config.EAAJJGEMLMA(PAPJDGEPNMB, HKEFFPBCFLD, PCLIMCJOOKL, out AIHIBIFENJL, out LJOMPOBEGII);
		}
		return false;
	}

	public FloatingTextManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private bool APENHKHDPLH(Vector3 NMKNAJPAIIM, out Vector2 MNJIFEKAMHN)
	{
		MNJIFEKAMHN = Vector2.zero;
		if (m_Canvas == null || m_Root == null)
		{
			return false;
		}
		Camera camera = m_WorldCamera;
		if (camera == null)
		{
			camera = Camera.main;
		}
		if (camera == null)
		{
			Debug.LogWarning("FloatingTextManager: World camera is null.");
			return false;
		}
		Vector3 vector = RectTransformUtility.WorldToScreenPoint(camera, NMKNAJPAIIM);
		Camera camera2 = null;
		if (m_Canvas.renderMode != RenderMode.ScreenSpaceOverlay)
		{
			camera2 = m_Canvas.worldCamera;
			if (camera2 == null)
			{
				camera2 = camera;
			}
		}
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Root, vector, camera2, out var localPoint))
		{
			return false;
		}
		MNJIFEKAMHN = localPoint;
		return true;
	}

	public void FJCKNDEFDKB(FloatingTextPreset AIHIBIFENJL, FloatingTextEmitter LJOMPOBEGII, Vector3 NMKNAJPAIIM, string EFAOABPGIJN)
	{
		Vector2 MNJIFEKAMHN;
		if (AIHIBIFENJL == null || LJOMPOBEGII == null || m_Root == null)
		{
			Debug.LogWarning("FloatingTextManager: Preset, animation preset, or Root is null.");
		}
		else if (APENHKHDPLH(NMKNAJPAIIM, out MNJIFEKAMHN))
		{
			LPGJJLFBFHO().PADJHECFOCO(AIHIBIFENJL, LJOMPOBEGII, EFAOABPGIJN, MNJIFEKAMHN);
		}
	}

	public FloatingTextConfig INPCDELNIBI()
	{
		return m_Config;
	}

	private FloatingTextView LPGJJLFBFHO()
	{
		if (m_ViewPrefab != null)
		{
			FloatingTextView floatingTextView = Object.Instantiate(m_ViewPrefab, m_Root, worldPositionStays: false);
			floatingTextView.gameObject.SetActive(value: true);
			return floatingTextView;
		}
		return FloatingTextView.CPHAJOBJLKL(m_Root);
	}

	public void LEFEMHFPPKA(FloatingTextConfig OHOBGIGFMNL)
	{
		m_Config = OHOBGIGFMNL;
	}

	private void Awake()
	{
		IMEHFOJFKKB = this;
		if (m_Canvas == null)
		{
			m_Canvas = GetComponentInChildren<Canvas>();
		}
		if (m_Canvas != null && m_WorldCamera == null)
		{
			m_WorldCamera = m_Canvas.worldCamera;
		}
		if (m_Root == null && m_Canvas != null)
		{
			m_Root = m_Canvas.transform as RectTransform;
		}
	}
}
