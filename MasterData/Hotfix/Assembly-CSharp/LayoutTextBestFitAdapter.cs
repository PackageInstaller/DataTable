using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
[DisallowMultipleComponent]
[AddComponentMenu("UI/LayoutText BestFit Adapter", 12)]
public class LayoutTextBestFitAdapter : MonoBehaviour
{
	[SerializeField]
	private int bestFitMinSize = 12;

	[SerializeField]
	private int bestFitMaxSize;

	[SerializeField]
	private float fitReferenceWidth;

	private float HLFFENDDOOA = 1f;

	private Text LMMNKNHANJK;

	private RectTransform PELLKEJMBKO;

	private string ABMOJKMOADN;

	private float KBBOIOGAOBI = -1f;

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -41;
		/*Error near IL_0004: Unknown opcode: 0xC9*/;
	}

	private void LateUpdate()
	{
		JOMMFCKPDAB();
	}

	private void FLOHIFNPDPH()
	{
		Awake();
		JOMMFCKPDAB(KOIOGLNOFPH: true);
	}

	private void JOMMFCKPDAB(bool KOIOGLNOFPH = false)
	{
		KCAEHDOJOPF();
		if (!enabled || LMMNKNHANJK == null || PELLKEJMBKO == null || (!KOIOGLNOFPH && ABMOJKMOADN == LMMNKNHANJK.text && Mathf.Approximately(PELLKEJMBKO.rect.size.x, KBBOIOGAOBI)))
		{
			return;
		}
		ABMOJKMOADN = LMMNKNHANJK.text;
		KBBOIOGAOBI = PELLKEJMBKO.rect.size.x;
		if (LMMNKNHANJK.resizeTextForBestFit)
		{
			bestFitMinSize = LMMNKNHANJK.resizeTextMinSize;
			bestFitMaxSize = LMMNKNHANJK.resizeTextMaxSize;
			LMMNKNHANJK.resizeTextForBestFit = false;
		}
		fitReferenceWidth = Mathf.Max(0f, fitReferenceWidth);
		Vector2 gHGMNJDNGLI = new Vector2(fitReferenceWidth - HLFFENDDOOA, 50f);
		int num = FLDCLBLMHHC(gHGMNJDNGLI);
		if (num > 0)
		{
			if (LMMNKNHANJK.fontSize != num)
			{
				LMMNKNHANJK.fontSize = num;
				LayoutRebuilder.MarkLayoutForRebuild(PELLKEJMBKO);
			}
			ABMOJKMOADN = LMMNKNHANJK.text;
		}
	}

	private void Awake()
	{
		KCAEHDOJOPF();
	}

	private void KCAEHDOJOPF()
	{
		if (!LMMNKNHANJK)
		{
			LMMNKNHANJK = GetComponent<Text>();
		}
		if (!PELLKEJMBKO)
		{
			PELLKEJMBKO = GetComponent<RectTransform>();
		}
	}

	private int FLDCLBLMHHC(Vector2 GHGMNJDNGLI)
	{
		int num = Mathf.Max(1, bestFitMinSize);
		int num2 = Mathf.Max(Math.Max(num, bestFitMaxSize), num);
		TextGenerationSettings generationSettings = LMMNKNHANJK.GetGenerationSettings(GHGMNJDNGLI);
		generationSettings.resizeTextForBestFit = false;
		for (int num3 = num2; num3 >= num; num3--)
		{
			generationSettings.fontSize = num3;
			float num4 = LMMNKNHANJK.cachedTextGeneratorForLayout.GetPreferredWidth(LMMNKNHANJK.text, generationSettings) / LMMNKNHANJK.pixelsPerUnit;
			if (LMMNKNHANJK.horizontalOverflow == HorizontalWrapMode.Overflow || num4 <= GHGMNJDNGLI.x + 0.001f)
			{
				return num3;
			}
		}
		return num;
	}

	private void DENBIDPHKCB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -41;
		/*Error near IL_0004: Unknown opcode: 0xC9*/;
	}
}
