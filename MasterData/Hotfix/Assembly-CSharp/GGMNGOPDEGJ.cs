using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using LogEngine;
using UnityEngine;

public class GGMNGOPDEGJ : Singleton<GGMNGOPDEGJ>
{
	[CompilerGenerated]
	private sealed class OLIKJOHIAPK
	{
		public bool needDelayFrame;

		public SerializedLightProbes serializedLightProbes;

		public OPAIOHOAACK enumSceneType;

		internal void EFAPMHNJOAF(Action<object> act)
		{
			if (needDelayFrame)
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, act);
			}
			else
			{
				act(null);
			}
		}

		internal void DHCPFCNGAEM(object o)
		{
			LoggerHelper.Info("mylog: " + enumSceneType.ToString() + " 该场景没有探针，关闭");
			LightmapSettings.lightProbes = null;
			LightProbes.TetrahedralizeAsync();
		}

		public OLIKJOHIAPK()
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

		internal void PDKNDLJPPAE(object o)
		{
			LightmapSettings.lightProbes = null;
			LoggerHelper.Info("mylog: 切换场景的探针为: " + serializedLightProbes.lightProbes.name);
			serializedLightProbes.KNHCFMMCAAJ();
		}
	}

	private Dictionary<OPAIOHOAACK, SerializedLightProbes> BFJKLGOOFPP;

	private OPAIOHOAACK FFFENGOLGEL;

	public OPAIOHOAACK MOLDBGCPHMJ
	{
		get
		{
			return FFFENGOLGEL;
		}
		set
		{
			FFFENGOLGEL = value;
		}
	}

	protected override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		BFJKLGOOFPP = new Dictionary<OPAIOHOAACK, SerializedLightProbes>();
	}

	public void HIBNLGCCOFA(OPAIOHOAACK IHDOLLGDFEG, SerializedLightProbes MEELODAOFLK)
	{
		if (BFJKLGOOFPP.ContainsKey(IHDOLLGDFEG))
		{
			BFJKLGOOFPP.set_Item(IHDOLLGDFEG, MEELODAOFLK);
		}
		else
		{
			BFJKLGOOFPP.Add(IHDOLLGDFEG, MEELODAOFLK);
		}
	}

	public void ODPBIIOOGJG(OPAIOHOAACK FHDLBDNJBBA)
	{
		OLIKJOHIAPK CS_0024_003C_003E8__locals13 = new OLIKJOHIAPK();
		CS_0024_003C_003E8__locals13.enumSceneType = FHDLBDNJBBA;
		if (Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM != OPAIOHOAACK.HallScene && Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM != OPAIOHOAACK.Lobby)
		{
			return;
		}
		CS_0024_003C_003E8__locals13.needDelayFrame = CS_0024_003C_003E8__locals13.enumSceneType != OPAIOHOAACK.LobbyGachaGunShow;
		if (BFJKLGOOFPP.TryGetValue(CS_0024_003C_003E8__locals13.enumSceneType, out CS_0024_003C_003E8__locals13.serializedLightProbes))
		{
			if (FFFENGOLGEL != CS_0024_003C_003E8__locals13.enumSceneType || FFFENGOLGEL == OPAIOHOAACK.None || (LightmapSettings.lightProbes == null && CS_0024_003C_003E8__locals13.serializedLightProbes.lightProbes != null))
			{
				CS_0024_003C_003E8__locals13.EFAPMHNJOAF((object o) =>
				{
					LightmapSettings.lightProbes = null;
					LoggerHelper.Info("mylog: 切换场景的探针为: " + CS_0024_003C_003E8__locals13.serializedLightProbes.lightProbes.name);
					CS_0024_003C_003E8__locals13.serializedLightProbes.KNHCFMMCAAJ();
				});
			}
		}
		else
		{
			CS_0024_003C_003E8__locals13.EFAPMHNJOAF((object o) =>
			{
				LoggerHelper.Info("mylog: " + CS_0024_003C_003E8__locals13.enumSceneType.ToString() + " 该场景没有探针，关闭");
				LightmapSettings.lightProbes = null;
				LightProbes.TetrahedralizeAsync();
			});
		}
		FFFENGOLGEL = CS_0024_003C_003E8__locals13.enumSceneType;
	}
}
