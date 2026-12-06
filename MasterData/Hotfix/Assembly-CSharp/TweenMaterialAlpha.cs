using System.Linq;
using DG.Tweening;
using UnityEngine;

public class TweenMaterialAlpha : TweenMono
{
	public float AlphaFrom;

	public float AlphaTo;

	public string[] RefMaterial;

	public string[] Property;

	[Range(0f, 1f)]
	public float Range;

	private int LHNAPLDNHIF;

	private Color NADGGPPKJHP;

	public override void ANGLPNEHDMB()
	{
	}

	public override void HBGHGKJEBNF()
	{
	}

	public override void OFCHJEBIIKP()
	{
	}

	private int CMHGEDJMCAC(string JJHIEGJDPCP)
	{
		for (int i = 0; i < RefMaterial.Length; i++)
		{
			if (RefMaterial[i].Equals(JJHIEGJDPCP))
			{
				return i;
			}
		}
		return -1;
	}

	public override void PADJHECFOCO()
	{
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer == null)
			{
				continue;
			}
			Material[] materials = renderer.materials;
			foreach (Material material in materials)
			{
				string text = material.name.Replace(" (Instance)", "");
				int num = CMHGEDJMCAC(text);
				if (RefMaterial.Contains(text) && num != -1)
				{
					string[] array = Property[num].Split(FOLNGIKNDAM.DLOCGCPIOLD);
					foreach (string property in array)
					{
						int nameID = Shader.PropertyToID(property);
						Color color = material.GetColor(nameID);
						material.SetColor(nameID, new Color(color.r, color.g, color.b, color.a * AlphaFrom));
						material.DOFade(AlphaTo, property, duration * Range).SetEase(easeType).SetDelay(delay)
							.SetLoops(loop, looptype)
							.SetAutoKill(autoKillOnCompletion: true)
							.PlayForward();
					}
				}
			}
		}
	}
}
