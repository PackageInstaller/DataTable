using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ExplosionBoom : MonoBehaviour
{
	public int damageNum;

	public float recoilSize;

	public FIOBGBFIHDB elementProperty;

	private AJKNCHEJGEA IGGJIGCDGHA;

	public void PCIKKIOHMNI()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
	}

	public void PAGMNEMCPAH()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void OnDisable()
	{
		damageNum = 0;
	}

	[CompilerGenerated]
	private void OEFLCGBPFOA(object BPHHALPPCME)
	{
		PAGMNEMCPAH();
		PCIKKIOHMNI();
	}

	public void NHLNHGCMBBC(float EKEMCDHGNKL)
	{
		bool flag = false;
		int count = elementProperty.PCKKJKAIPJN.Count;
		for (int i = 0; i < count; i++)
		{
			if (elementProperty.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().MJBCHJDKKCF)
			{
				flag = true;
			}
		}
		Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, EKEMCDHGNKL);
		foreach (Collider2D collider2D in array)
		{
			if (collider2D.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
			{
				MonsterBase component = collider2D.GetComponent<MonsterBase>();
				component.NHMNKCHKFHM(damageNum);
				if (flag && Random.Range(0, 100) < 15)
				{
					component.INAFBJKNNGD(new HFEPACNDFPD(elementProperty));
				}
			}
		}
		PCIKKIOHMNI();
		IGGJIGCDGHA = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(1.3f, (object BPHHALPPCME) =>
		{
			PAGMNEMCPAH();
			PCIKKIOHMNI();
		});
	}

	public ExplosionBoom()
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
}
