using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class NumberText : MonoBehaviour
{
	private Text EFAOABPGIJN;

	[SerializeField]
	[Header("持续时间")]
	private float duration;

	[Header("显示小数点位数")]
	[SerializeField]
	private int frictionCount;

	private float DMPMMDJONKM;

	private float FKDGPJPAIAP;

	private float BOJNAIKEGPE;

	private bool AJFOPBEKJPA;

	private float LMPKNNDBFFF;

	private string AIAFDDCICKI;

	private Func<float, string> DGPJHJEEFGL;

	public bool AKPBKEPENNO => AJFOPBEKJPA;

	private void GJENJPIJCLI(float INBEPFFJIJG)
	{
		DMPMMDJONKM = INBEPFFJIJG;
		if (EFAOABPGIJN != null)
		{
			if (DGPJHJEEFGL != null)
			{
				string text = DGPJHJEEFGL(INBEPFFJIJG);
				EFAOABPGIJN.text = text;
			}
			else
			{
				EFAOABPGIJN.text = DMPMMDJONKM.ToString(AIAFDDCICKI);
			}
		}
	}

	public void FGJKKIAINKM(int LGBKMADJNPD, bool CAHNGHENMPE)
	{
		FKDGPJPAIAP = LGBKMADJNPD;
		if (CAHNGHENMPE)
		{
			LKBAFFCNBMF();
		}
		else
		{
			GJENJPIJCLI(FKDGPJPAIAP);
		}
	}

	public NumberText()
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

	private void Update()
	{
		if (AJFOPBEKJPA)
		{
			float deltaTime = Time.deltaTime;
			LMPKNNDBFFF += deltaTime;
			if (LMPKNNDBFFF < duration)
			{
				GJENJPIJCLI(Mathf.Lerp(BOJNAIKEGPE, FKDGPJPAIAP, LMPKNNDBFFF / duration));
				return;
			}
			GJENJPIJCLI(FKDGPJPAIAP);
			AJFOPBEKJPA = false;
		}
	}

	public void DDCCEPJFNBH(Func<float, string> GLOMABFJPLO)
	{
		DGPJHJEEFGL = GLOMABFJPLO;
	}

	private void OnValidate()
	{
		EFAOABPGIJN = GetComponent<Text>();
		AIAFDDCICKI = ((frictionCount > 0) ? $"F{frictionCount}" : "F0");
	}

	private void LKBAFFCNBMF()
	{
		if (duration <= 0f)
		{
			GJENJPIJCLI(FKDGPJPAIAP);
			return;
		}
		AJFOPBEKJPA = true;
		LMPKNNDBFFF = 0f;
		BOJNAIKEGPE = DMPMMDJONKM;
	}

	private void Awake()
	{
		if (EFAOABPGIJN == null)
		{
			EFAOABPGIJN = GetComponent<Text>();
		}
		AIAFDDCICKI = ((frictionCount > 0) ? $"F{frictionCount}" : "F0");
	}

	public void FGJKKIAINKM(float LGBKMADJNPD, bool CAHNGHENMPE)
	{
		FKDGPJPAIAP = LGBKMADJNPD;
		if (CAHNGHENMPE)
		{
			LKBAFFCNBMF();
		}
		else
		{
			GJENJPIJCLI(FKDGPJPAIAP);
		}
	}
}
