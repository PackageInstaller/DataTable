using LogEngine;
using UnityEngine;

[DisallowMultipleComponent]
public class DebugDarKovReconnect : DarKovMonoDebugBase<DebugDarKovReconnect>
{
	private const string BJHCINKIEBB = "断线重连测试";

	private string DDDCJOPPKIA
	{
		get
		{
			if (!Application.isPlaying || DMAIBPDOCDD.MHCICDPBNPD == null)
			{
				return "-（不在局内）";
			}
			return DMAIBPDOCDD.MHCICDPBNPD.HONHLOHHEBI.ToString();
		}
	}

	private string HGMNEGLFFND
	{
		get
		{
			if (!Application.isPlaying || DMAIBPDOCDD.MHLBKMBMMJI == null || !DMAIBPDOCDD.MHLBKMBMMJI.CIKEBGHPHMG())
			{
				return "否";
			}
			return "是";
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "断线重连测试";
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private void OFGFICIJEMC()
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI == null)
		{
			LoggerHelper.Error("[新暗区重连诊断][测试] darKovMatchMgr 为空，可能不在局内");
			return;
		}
		if (!gBOPGKBJMFI.CIKEBGHPHMG())
		{
			LoggerHelper.Error("[新暗区重连诊断][测试] 当前无可重连房间（RoomId==0），请先进入暗区战局");
			return;
		}
		LoggerHelper.Info("[新暗区重连诊断][测试] 手动强跑重连流程 ReconnectDarKovGameFromLobby（重拨网关，旧 socket 自动断）");
		gBOPGKBJMFI.BPHCOKMGLMD();
	}
}
