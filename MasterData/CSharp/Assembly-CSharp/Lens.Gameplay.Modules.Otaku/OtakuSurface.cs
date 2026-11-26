using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Otaku;

[ExecuteInEditMode]
public class OtakuSurface : BaseOtakuPlane
{
	public static List<OtakuSurface> allSurface = new List<OtakuSurface>();

	public OtakuSurfaceType surfaceType;

	public int surfaceId;

	public void SetId(int id)
	{
		surfaceId = id;
	}

	private void OnEnable()
	{
		allSurface.Add(this);
	}

	private void OnDisable()
	{
		allSurface.Remove(this);
		showView = false;
	}
}
