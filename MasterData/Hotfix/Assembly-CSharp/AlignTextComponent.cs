using System.Collections.Generic;
using System.Text;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class AlignTextComponent : BaseMeshEffect
{
	[Tooltip("该行文本长度和行宽之间的可容许的空格宽度（受font Size影响，从右往左的空格宽度）")]
	public float alignCharCount = 2f;

	[Tooltip("减去该数值后不受行间距调整的最小文本宽度（受font Size影响，从左往右的文本长度）")]
	public float notAlignCharCount = 0.6f;

	private IList<UICharInfo> MGGCOBLDEEP;

	private IList<UILineInfo> BIBABIBPBPP;

	private Text HKALECDKCIC;

	private StringBuilder CPDJDHEBIGJ;

	public override void ModifyMesh(VertexHelper IMKMEEMFBJP)
	{
		if (HKALECDKCIC == null)
		{
			HKALECDKCIC = GetComponent<Text>();
		}
		if (HKALECDKCIC == null)
		{
			LoggerHelper.Error("Missing Text Component!");
		}
		else
		{
			ACEFJCFGKFO(IMKMEEMFBJP);
		}
	}

	private void ACEFJCFGKFO(VertexHelper IMKMEEMFBJP)
	{
		if (HKALECDKCIC.text.Length == 0)
		{
			return;
		}
		BIBABIBPBPP = HKALECDKCIC.cachedTextGenerator.lines;
		CPDJDHEBIGJ = new StringBuilder(HKALECDKCIC.text);
		float num = 1f / HKALECDKCIC.pixelsPerUnit;
		float width = HKALECDKCIC.rectTransform.rect.width;
		_ = HKALECDKCIC.rectTransform.rect.width;
		_ = HKALECDKCIC.rectTransform.rect.x;
		_ = HKALECDKCIC.fontSize / 2;
		_ = HKALECDKCIC.rectTransform.rect.height;
		_ = HKALECDKCIC.rectTransform.rect.y;
		_ = HKALECDKCIC.fontSize / 2;
		BIBABIBPBPP = HKALECDKCIC.cachedTextGenerator.lines;
		MGGCOBLDEEP = HKALECDKCIC.cachedTextGenerator.characters;
		int count = BIBABIBPBPP.Count;
		int num2 = HKALECDKCIC.cachedTextGenerator.characterCount - 1;
		int num3 = 0;
		for (int i = 0; i < count - 1; i++)
		{
			int num4 = ((i + 1 >= count) ? (num2 - 1) : (BIBABIBPBPP.get_Item(i + 1).startCharIdx - 1));
			int num5 = num4 - BIBABIBPBPP.get_Item(i).startCharIdx + 1;
			float num6 = 0f;
			for (int j = BIBABIBPBPP.get_Item(i).startCharIdx; j <= num4; j++)
			{
				num6 += MGGCOBLDEEP.get_Item(j).charWidth;
			}
			num6 *= num;
			bool flag = num6 >= width - alignCharCount * (float)HKALECDKCIC.fontSize * num && num6 < width - notAlignCharCount * (float)HKALECDKCIC.fontSize * num;
			float num7 = ((num5 > 1) ? ((width - num6) / (float)(num5 - 1)) : 0f);
			float num8 = 0f;
			UIVertex vertex = default;
			IMKMEEMFBJP.PopulateUIVertex(ref vertex, (BIBABIBPBPP.get_Item(i).startCharIdx - num3) * 4);
			float x = vertex.position.x;
			float num9 = x;
			for (int k = BIBABIBPBPP.get_Item(i).startCharIdx; k <= num4; k++)
			{
				if (Mathf.Abs(MGGCOBLDEEP.get_Item(k).charWidth - 0f) > Mathf.Epsilon)
				{
					if (flag)
					{
						int num10 = k - num3;
						IMKMEEMFBJP.PopulateUIVertex(ref vertex, num10 * 4);
						float x2 = vertex.position.x;
						float num11 = Mathf.Abs(x2 - num9);
						if (k != BIBABIBPBPP.get_Item(i).startCharIdx)
						{
							num8 += MGGCOBLDEEP.get_Item(k).charWidth * num + num7 + (num11 - MGGCOBLDEEP.get_Item(k).charWidth * num);
						}
						float gDGHNDCCFDB = x + num8;
						LPFHCCGGBCE(IMKMEEMFBJP, num10, gDGHNDCCFDB);
						num9 = x2;
					}
				}
				else
				{
					num3++;
				}
			}
		}
	}

	private void LPFHCCGGBCE(VertexHelper IMKMEEMFBJP, int LMOJOLOLOCJ, float GDGHNDCCFDB)
	{
		UIVertex vertex = default;
		IMKMEEMFBJP.PopulateUIVertex(ref vertex, LMOJOLOLOCJ * 4);
		UIVertex vertex2 = default;
		IMKMEEMFBJP.PopulateUIVertex(ref vertex2, LMOJOLOLOCJ * 4 + 1);
		UIVertex vertex3 = default;
		IMKMEEMFBJP.PopulateUIVertex(ref vertex3, LMOJOLOLOCJ * 4 + 2);
		UIVertex vertex4 = default;
		IMKMEEMFBJP.PopulateUIVertex(ref vertex4, LMOJOLOLOCJ * 4 + 3);
		float num = vertex2.position.x - vertex.position.x;
		vertex.position.x = GDGHNDCCFDB;
		vertex4.position.x = GDGHNDCCFDB;
		vertex2.position.x = GDGHNDCCFDB + num;
		vertex3.position.x = GDGHNDCCFDB + num;
		IMKMEEMFBJP.SetUIVertex(vertex, LMOJOLOLOCJ * 4);
		IMKMEEMFBJP.SetUIVertex(vertex2, LMOJOLOLOCJ * 4 + 1);
		IMKMEEMFBJP.SetUIVertex(vertex3, LMOJOLOLOCJ * 4 + 2);
		IMKMEEMFBJP.SetUIVertex(vertex4, LMOJOLOLOCJ * 4 + 3);
	}
}
