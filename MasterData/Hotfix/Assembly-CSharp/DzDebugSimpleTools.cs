using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class DzDebugSimpleTools : DzMonoDebugBase<DzDebugSimpleTools>
{
	public uint serverId;

	public uint itemId;

	public int itemNum = 1;

	public bool useSpec;

	public int windowType = 1;

	public override string NFOHNMBCPAM()
	{
		return "暗区辅助工具";
	}

	private void GNAGFFBPOLM()
	{
		BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		if (bDMBBEEBBJP == null)
		{
			LoggerHelper.Error("没有主玩家");
			return;
		}
		if (serverId == 0)
		{
			LoggerHelper.Error("没有输入想要查询的物体ID");
			return;
		}
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(serverId, out var PLJIMODMACH))
		{
			LoggerHelper.Error($"根据输入ID没有查询到物体，ID:{serverId}");
			return;
		}
		float num = DMAIBPDOCDD.CNEGNMJOJDI.JJDEKHBHJII(bDMBBEEBBJP, PLJIMODMACH);
		LoggerHelper.Error($"目标:({PLJIMODMACH.DIMLPEDMIBI.FMFKPIGFEJD.name})与人形的距离为：{num}");
	}

	private void OBBFGHGHGON()
	{
		if (itemId == 0)
		{
			return;
		}
		if (itemNum == 0)
		{
			itemNum = 1;
		}
		if (useSpec)
		{
			if (windowType == 1)
			{
				CDCPFBBPNCD.OIBGJMBOCNN lCHDHKPOFMB = new CDCPFBBPNCD.OIBGJMBOCNN(itemId, itemNum, null);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneItemDetailsDialog, lCHDHKPOFMB);
			}
			else if (windowType == 2)
			{
				CDCPFBBPNCD.OIBGJMBOCNN lCHDHKPOFMB2 = new CDCPFBBPNCD.OIBGJMBOCNN(itemId, itemNum, null);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneSpecialItemDetailsDialog, lCHDHKPOFMB2);
			}
			else
			{
				Debug.LogError("错误的弹窗类型");
			}
		}
		else
		{
			JKPFGPHNHNE.EDOBMDCJEDJ?.JDAJJEELHDF(itemId, itemNum);
		}
	}
}
