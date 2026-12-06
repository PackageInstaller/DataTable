using GF2.FixedMath;

public class OCDADMHMIHM
{
	private const int CGPFNILEKAG = 1201;

	private const int PKBCBAPLINA = 1202;

	public uint KHDHHLAHOAH;

	public MBOPOGBKPID[] KBJPAHEHDAM;

	private void PDIMDGBNPHM(JGPJCNIDCEF JCHFKGHKDAF, uint HDBFGMFFHOE)
	{
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(';');
		if (array.Length < 3)
		{
			ICGIBJMKKJL.HCACLDKOOCC("传送点动态参数错误,无法解析成两个传送位置");
			return;
		}
		string[] array2 = array[0].Split(',');
		if (array2.Length != 3 || !int.TryParse(array2[0], out var result) || !int.TryParse(array2[1], out var result2) || !int.TryParse(array2[2], out var result3))
		{
			ICGIBJMKKJL.HCACLDKOOCC("传送点动态参数错误,LeftPoint数据无法解析");
			return;
		}
		string[] array3 = array[1].Split(',');
		uint result7;
		if (array3.Length != 3 || !int.TryParse(array3[0], out var result4) || !int.TryParse(array3[1], out var result5) || !int.TryParse(array3[2], out var result6))
		{
			ICGIBJMKKJL.HCACLDKOOCC("传送点动态参数错误,RightPoint数据无法解析");
		}
		else if (uint.TryParse(array[2], out result7))
		{
			KBJPAHEHDAM = new MBOPOGBKPID[2];
			fixV3 hIBJHKBGELE = new fixV3(result, result2, result3);
			fixV3 hIBJHKBGELE2 = new fixV3(result4, result5, result6);
			KBJPAHEHDAM[0] = EEBCFOMKKJE.NNBEDCOIOPC(hIBJHKBGELE, result7, HDBFGMFFHOE, PNNMPGNPNLD.Teleport, MAJJKGOBIAC.LCJGKPGCDHA.NNBGACALBLI.CLHNPNCDDMP.HMHLJALBFFL.Interaction);
			KBJPAHEHDAM[1] = EEBCFOMKKJE.NNBEDCOIOPC(hIBJHKBGELE2, result7, HDBFGMFFHOE, PNNMPGNPNLD.Teleport, MAJJKGOBIAC.LCJGKPGCDHA.NNBGACALBLI.CLHNPNCDDMP.HMHLJALBFFL.Interaction);
			KHDHHLAHOAH = 1u;
		}
	}

	public static bool AJMMDNLNKAH(PKMPPCKFFBA EBFPIMBCJIN, out OCDADMHMIHM FPOFINPHCPF)
	{
		PMGDNBGNODK pMGDNBGNODK = EBFPIMBCJIN.JKHMLMIAGKA;
		if (pMGDNBGNODK == PMGDNBGNODK.PreStair || pMGDNBGNODK == PMGDNBGNODK.PreTeleportation)
		{
			FPOFINPHCPF = new OCDADMHMIHM();
			FPOFINPHCPF.MCJIKJFDIIN(EBFPIMBCJIN.OMONPKEONDC, EBFPIMBCJIN.JKHMLMIAGKA, EBFPIMBCJIN.MKCJOCBBDMM);
			return true;
		}
		FPOFINPHCPF = null;
		return false;
	}

	private void OJCOOOGMBLC(JGPJCNIDCEF JCHFKGHKDAF, uint HDBFGMFFHOE)
	{
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(';');
		if (array.Length != 2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("预设梯子动态参数错误,无法解析成两个攀爬点");
			return;
		}
		string[] array2 = array[0].Split(',');
		if (array2.Length != 2 || !int.TryParse(array2[0], out var result) || !int.TryParse(array2[1], out var result2))
		{
			ICGIBJMKKJL.HCACLDKOOCC("预设梯子动态参数错误,Up点数据无法解析");
			return;
		}
		string[] array3 = array[1].Split(',');
		if (array3.Length != 2 || !int.TryParse(array3[0], out var result3) || !int.TryParse(array3[1], out var result4))
		{
			ICGIBJMKKJL.HCACLDKOOCC("预设梯子动态参数错误,Down点数据无法解析");
			return;
		}
		KBJPAHEHDAM = new MBOPOGBKPID[2];
		fixV3 hIBJHKBGELE = fixV3.EPKDOJLJKKD(DKJAJHIHMBN.OHHFMIKLOGE((short)result, (short)result2).NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB);
		fixV3 hIBJHKBGELE2 = fixV3.EPKDOJLJKKD(DKJAJHIHMBN.OHHFMIKLOGE((short)result3, (short)result4).NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB);
		KBJPAHEHDAM[0] = EEBCFOMKKJE.NNBEDCOIOPC(hIBJHKBGELE, 1201u, HDBFGMFFHOE, PNNMPGNPNLD.Up, MAJJKGOBIAC.LCJGKPGCDHA.NNBGACALBLI.CLHNPNCDDMP.HMHLJALBFFL.Interaction);
		KBJPAHEHDAM[1] = EEBCFOMKKJE.NNBEDCOIOPC(hIBJHKBGELE2, 1202u, HDBFGMFFHOE, PNNMPGNPNLD.Down, MAJJKGOBIAC.LCJGKPGCDHA.NNBGACALBLI.CLHNPNCDDMP.HMHLJALBFFL.Interaction);
	}

	public void MCJIKJFDIIN(JGPJCNIDCEF JCHFKGHKDAF, PMGDNBGNODK PAPJDGEPNMB, uint FJLPDJOIEAI)
	{
		switch (PAPJDGEPNMB)
		{
		case PMGDNBGNODK.PreTeleportation:
			PDIMDGBNPHM(JCHFKGHKDAF, FJLPDJOIEAI);
			break;
		case PMGDNBGNODK.PreStair:
			OJCOOOGMBLC(JCHFKGHKDAF, FJLPDJOIEAI);
			break;
		}
	}

	public OCDADMHMIHM()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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
