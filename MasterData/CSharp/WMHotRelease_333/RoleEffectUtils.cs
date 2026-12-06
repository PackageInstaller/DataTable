using UnityEngine;

public class RoleEffectUtils
{
	private static Vector3 particleFilpY = new Vector3(0f, 1f, 0f);

	private static Vector3 particleFilpX = new Vector3(1f, 0f, 0f);

	public static void FlipStretchedBillborad(GameObject eff, bool flip)
	{
		ParticleSystemRenderer[] componentsInChildren = eff.GetComponentsInChildren<ParticleSystemRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].renderMode == ParticleSystemRenderMode.Stretch)
			{
				componentsInChildren[i].flip = ((!flip) ? Vector3.zero : particleFilpY);
			}
			else if (componentsInChildren[i].renderMode == ParticleSystemRenderMode.Billboard || componentsInChildren[i].renderMode == ParticleSystemRenderMode.HorizontalBillboard || componentsInChildren[i].renderMode == ParticleSystemRenderMode.VerticalBillboard)
			{
				componentsInChildren[i].flip = ((!flip) ? Vector3.zero : particleFilpX);
			}
			else if (componentsInChildren[i].renderMode == ParticleSystemRenderMode.Mesh && componentsInChildren[i].GetComponent<ParticleSystem>().main.scalingMode == ParticleSystemScalingMode.Local)
			{
				Vector3 localScale = componentsInChildren[i].transform.localScale;
				float x = localScale.x;
				if (flip)
				{
					localScale.x = ((!(x > 0f)) ? x : (x * -1f));
				}
				else
				{
					localScale.x = ((!(x < 0f)) ? x : (x * -1f));
				}
				componentsInChildren[i].transform.localScale = localScale;
			}
		}
	}
}
