using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/TextSpacing")]
public class TextSpacing : BaseMeshEffect
{
	public enum FNBNEEFHDKE
	{
		Left,
		Center,
		Right
	}

	public struct IMLAIKGNCEA
	{
		private int MLBIBEDLMOK;

		private int KJHGEHHNDEN;

		private int MIGFJICJLIE;

		public int JHOIGCEKBJH => MLBIBEDLMOK;

		public int EPPEHKKAPGK => KJHGEHHNDEN;

		public int PJIKAKFEBMO => MIGFJICJLIE;

		public IMLAIKGNCEA(int GJFBNECPFIA, int JKGKBGCPPDN)
		{
			MLBIBEDLMOK = GJFBNECPFIA;
			KJHGEHHNDEN = JKGKBGCPPDN * 6 - 1 + GJFBNECPFIA;
			MIGFJICJLIE = JKGKBGCPPDN * 6;
		}
	}

	[SerializeField]
	public float Spacing;

	private Vector3 AHOKGGBDJGK = Vector3.zero;

	public override void ModifyMesh(VertexHelper IMKMEEMFBJP)
	{
		if (!IsActive() || IMKMEEMFBJP.currentIndexCount == 0)
		{
			return;
		}
		Text component = GetComponent<Text>();
		if (component == null)
		{
			Debug.LogError("Missing Text Component");
			return;
		}
		FNBNEEFHDKE fNBNEEFHDKE = ((component.alignment != TextAnchor.LowerLeft && component.alignment != TextAnchor.MiddleLeft && component.alignment != TextAnchor.UpperLeft) ? ((component.alignment == TextAnchor.LowerCenter || component.alignment == TextAnchor.MiddleCenter || component.alignment == TextAnchor.UpperCenter) ? FNBNEEFHDKE.Center : FNBNEEFHDKE.Right) : FNBNEEFHDKE.Left);
		List<UIVertex> list = new List<UIVertex>();
		IMKMEEMFBJP.GetUIVertexStream(list);
		string[] array = component.text.Split(FOLNGIKNDAM.AMCLHIDDLND);
		IMLAIKGNCEA[] array2 = new IMLAIKGNCEA[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2.Length == 1)
			{
				array2[i] = new IMLAIKGNCEA(0, array[i].Length);
				break;
			}
			if (i == 0)
			{
				array2[i] = new IMLAIKGNCEA(0, array[i].Length);
			}
			else if (i > 0 && i < array2.Length - 1)
			{
				array2[i] = new IMLAIKGNCEA(array2[i - 1].EPPEHKKAPGK + 1, array[i].Length);
			}
			else
			{
				array2[i] = new IMLAIKGNCEA(array2[i - 1].EPPEHKKAPGK + 1, array[i].Length);
			}
		}
		for (int j = 0; j < array2.Length; j++)
		{
			for (int k = array2[j].JHOIGCEKBJH; k <= array2[j].EPPEHKKAPGK; k++)
			{
				if (k < 0 || k >= list.Count)
				{
					continue;
				}
				UIVertex vertex = list.get_Item(k);
				switch (fNBNEEFHDKE)
				{
				case FNBNEEFHDKE.Left:
					AHOKGGBDJGK.x = Spacing * (float)((k - array2[j].JHOIGCEKBJH) / 6);
					break;
				case FNBNEEFHDKE.Right:
					AHOKGGBDJGK.x = Spacing * (float)((k - array2[j].EPPEHKKAPGK) / 6);
					break;
				default:
				{
					int num = array2[j].EPPEHKKAPGK - array2[j].JHOIGCEKBJH;
					if (j == array2.Length - 1)
					{
						num += 6;
					}
					float num2 = ((num / 6 % 2 == 0) ? 0.5f : 0f);
					AHOKGGBDJGK.x = Spacing * ((float)((k - array2[j].JHOIGCEKBJH) / 6 - num / 12) + num2);
					break;
				}
				}
				vertex.position += AHOKGGBDJGK;
				if (k % 6 <= 2)
				{
					IMKMEEMFBJP.SetUIVertex(vertex, k / 6 * 4 + k % 6);
				}
				if (k % 6 == 4)
				{
					IMKMEEMFBJP.SetUIVertex(vertex, k / 6 * 4 + k % 6 - 1);
				}
			}
		}
	}
}
