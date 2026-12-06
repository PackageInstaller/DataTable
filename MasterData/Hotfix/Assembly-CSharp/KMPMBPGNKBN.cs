using System;
using UnityEngine;

public class KMPMBPGNKBN : NDJHGLCBJBB
{
	private ICMICCIPGCJ LLDBHNONHIM;

	private ICMICCIPGCJ KCAGMPNPJOE;

	private LFIFFNBAGPJ GHINHJOIHBJ;

	private LFIFFNBAGPJ FCIGBDHGKOA;

	public override void CHODNIJENFO(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH)
	{
		if (DBNHKJJAILO.TryGetValue(CJDMLLCOCGH, out var value))
		{
			HNPDKPBBNJF.EJIOKCJNFOL(value.hintContainer, JLDANEKNAAH: false);
		}
		base.CHODNIJENFO(CJDMLLCOCGH);
	}

	private void HCPAKDIIFGK()
	{
		bool num = GHINHJOIHBJ == LFIFFNBAGPJ.None || GHINHJOIHBJ == LFIFFNBAGPJ.LeftStick;
		bool flag = GHINHJOIHBJ == LFIFFNBAGPJ.None || GHINHJOIHBJ == LFIFFNBAGPJ.RightStick;
		if (num && LLDBHNONHIM != null)
		{
			LLDBHNONHIM.Update(Time.unscaledDeltaTime);
		}
		if (flag && KCAGMPNPJOE != null)
		{
			KCAGMPNPJOE.Update(Time.unscaledDeltaTime);
		}
		if (GHINHJOIHBJ == LFIFFNBAGPJ.None)
		{
			if (LLDBHNONHIM != null && LLDBHNONHIM.JMPMDLNJKKJ)
			{
				GHINHJOIHBJ = LFIFFNBAGPJ.LeftStick;
			}
			else if (KCAGMPNPJOE != null && KCAGMPNPJOE.JMPMDLNJKKJ)
			{
				GHINHJOIHBJ = LFIFFNBAGPJ.RightStick;
			}
		}
		else if (GHINHJOIHBJ == LFIFFNBAGPJ.LeftStick && (LLDBHNONHIM == null || !LLDBHNONHIM.JMPMDLNJKKJ))
		{
			GHINHJOIHBJ = LFIFFNBAGPJ.None;
		}
		else if (GHINHJOIHBJ == LFIFFNBAGPJ.RightStick && (KCAGMPNPJOE == null || !KCAGMPNPJOE.JMPMDLNJKKJ))
		{
			GHINHJOIHBJ = LFIFFNBAGPJ.None;
		}
	}

	protected override void OnUpdate()
	{
		HCPAKDIIFGK();
	}

	public override void Init()
	{
	}

	public void PNBLFNKLLPM(LFIFFNBAGPJ FNLGMCFAJHB, FLPKJEKIMAL AMHPDHGLKIM, FLPKJEKIMAL CPPLMJNHOAK, Action AOEBMFHPIOO, OHAMIDKEPBF ADDMDBCAGBB, object LCHDHKPOFMB = null, GFPSHintContainer MEDBFFEIMGC = null, bool IDEFIGIGMHI = false)
	{
		switch (FNLGMCFAJHB)
		{
		case LFIFFNBAGPJ.LeftStick:
			LLDBHNONHIM = new ICMICCIPGCJ(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick, AMHPDHGLKIM, CPPLMJNHOAK, AOEBMFHPIOO, ADDMDBCAGBB, LCHDHKPOFMB, MEDBFFEIMGC, IDEFIGIGMHI);
			break;
		case LFIFFNBAGPJ.RightStick:
			KCAGMPNPJOE = new ICMICCIPGCJ(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick, AMHPDHGLKIM, CPPLMJNHOAK, AOEBMFHPIOO, ADDMDBCAGBB, LCHDHKPOFMB, MEDBFFEIMGC, IDEFIGIGMHI);
			break;
		}
	}

	public override void FKBEHNIDJED()
	{
		base.FKBEHNIDJED();
	}

	public override void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
	}

	public override void HJKOMFCNEKL()
	{
		if (LLDBHNONHIM != null)
		{
			LLDBHNONHIM.PPDFDNHBAIB();
			LLDBHNONHIM = null;
		}
		if (KCAGMPNPJOE != null)
		{
			KCAGMPNPJOE.PPDFDNHBAIB();
			KCAGMPNPJOE = null;
		}
		FCIGBDHGKOA = LFIFFNBAGPJ.None;
		base.HJKOMFCNEKL();
	}

	public KMPMBPGNKBN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}
}
