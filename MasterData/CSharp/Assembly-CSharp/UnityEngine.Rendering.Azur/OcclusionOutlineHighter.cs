using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class OcclusionOutlineHighter : MonoBehaviour
{
	public delegate void HighlighterChange(int ID);

	public delegate void HighlightersReset();

	[SerializeField]
	private HighlighterSettings highlighterSettings = new HighlighterSettings();

	public bool findRenderers = true;

	[SerializeField]
	private List<HighlighterRenderer> renderers = new List<HighlighterRenderer>();

	[SerializeField]
	[HideInInspector]
	private int id = -1;

	[SerializeField]
	private bool showRenderBounds;

	[SerializeField]
	private bool showScreenAdjustedRenderBounds;

	public HighlighterSettings Settings => highlighterSettings;

	public List<HighlighterRenderer> Renderers
	{
		get
		{
			return renderers;
		}
		set
		{
			renderers = value;
		}
	}

	public int ID => id;

	public static event HighlighterChange OnHighlighterValidate;

	public static event HighlightersReset OnHighlighterReset;

	public static void HighlighterValidate(int ID)
	{
	}

	public static void HighlightersNeedReset()
	{
	}

	public void HighlighterValidate()
	{
	}

	public void OnDrawGizmos()
	{
	}

	public void OnEnable()
	{
	}

	public void OnDisable()
	{
	}

	public void OnDestroy()
	{
	}

	public void Setup()
	{
	}

	public void GetRenderers()
	{
	}

	public void GetRenderersInChildren()
	{
	}

	public void GetRenderersInComponents()
	{
	}
}
