using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class JAMGMAMHGEE
{
	private static void FNKAPIBKMBI(List<UIVertex> CAEJPILLHOL, Color32 DEMILDDLMBN, int CONEILLICCH, int JCECOLIPJCB, float MDLJCPCEJCM, float JNMGEKPDOCF)
	{
		int num = CAEJPILLHOL.Count + JCECOLIPJCB - CONEILLICCH;
		if (CAEJPILLHOL.Capacity < num)
		{
			CAEJPILLHOL.Capacity = num;
		}
		for (int i = CONEILLICCH; i < JCECOLIPJCB; i++)
		{
			UIVertex uIVertex = CAEJPILLHOL.get_Item(i);
			CAEJPILLHOL.Add(uIVertex);
			Vector3 position = uIVertex.position;
			position.x += MDLJCPCEJCM;
			position.y += JNMGEKPDOCF;
			uIVertex.position = position;
			Color32 color = DEMILDDLMBN;
			color.a = (byte)(color.a * CAEJPILLHOL.get_Item(i).color.a / 255);
			uIVertex.color = color;
			CAEJPILLHOL.set_Item(i, uIVertex);
		}
	}

	public static void CDMJDHGJKLE(VertexHelper IMKMEEMFBJP, int CONEILLICCH, Color HCCFOHFCGHI, Vector2 KOGNPAGPIFG)
	{
		List<UIVertex> list = global::HEBADPJFAAP<UIVertex>.GMBACJEEACH();
		IMKMEEMFBJP.GetUIVertexStream(list);
		int num = (list.Count - CONEILLICCH) * 5;
		if (list.Capacity < num)
		{
			list.Capacity = num;
		}
		int count = list.Count;
		FNKAPIBKMBI(list, HCCFOHFCGHI, CONEILLICCH, list.Count, KOGNPAGPIFG.x, KOGNPAGPIFG.y);
		CONEILLICCH = count;
		int count2 = list.Count;
		FNKAPIBKMBI(list, HCCFOHFCGHI, CONEILLICCH, list.Count, KOGNPAGPIFG.x, 0f - KOGNPAGPIFG.y);
		CONEILLICCH = count2;
		int count3 = list.Count;
		FNKAPIBKMBI(list, HCCFOHFCGHI, CONEILLICCH, list.Count, 0f - KOGNPAGPIFG.x, KOGNPAGPIFG.y);
		CONEILLICCH = count3;
		_ = list.Count;
		FNKAPIBKMBI(list, HCCFOHFCGHI, CONEILLICCH, list.Count, 0f - KOGNPAGPIFG.x, 0f - KOGNPAGPIFG.y);
		IMKMEEMFBJP.Clear();
		IMKMEEMFBJP.AddUIVertexTriangleStream(list);
		global::HEBADPJFAAP<UIVertex>.GCOIBHGFMOC(list);
	}

	private static void BOFAPHAAGOP(List<UIVertex> CAEJPILLHOL, Color32 DEMILDDLMBN, int CONEILLICCH, int JCECOLIPJCB, float MDLJCPCEJCM, float JNMGEKPDOCF)
	{
		FNKAPIBKMBI(CAEJPILLHOL, DEMILDDLMBN, CONEILLICCH, JCECOLIPJCB, MDLJCPCEJCM, JNMGEKPDOCF);
	}

	public static void MFFBFJGEHEB(VertexHelper IMKMEEMFBJP, int CONEILLICCH, Color HCCFOHFCGHI, Vector2 KOGNPAGPIFG)
	{
		List<UIVertex> list = global::HEBADPJFAAP<UIVertex>.GMBACJEEACH();
		IMKMEEMFBJP.GetUIVertexStream(list);
		BOFAPHAAGOP(list, HCCFOHFCGHI, CONEILLICCH, list.Count, KOGNPAGPIFG.x, KOGNPAGPIFG.y);
		IMKMEEMFBJP.Clear();
		IMKMEEMFBJP.AddUIVertexTriangleStream(list);
		global::HEBADPJFAAP<UIVertex>.GCOIBHGFMOC(list);
	}
}
