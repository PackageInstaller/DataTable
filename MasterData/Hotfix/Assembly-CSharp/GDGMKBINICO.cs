using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class GDGMKBINICO : KODADNOCELN
{
	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		if (KODADNOCELN.DDJOICBAOMO(615u) && Singleton<MNHIKANILBN>.Instance.MKOBEEGNMIE())
		{
			LNMAFCEEAKK jGLDNCBICLO = ((Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Lobby/LobbyMessageBoard/NewTodayMessage") > 0) ? LNMAFCEEAKK.NewRedPoint : LNMAFCEEAKK.None);
			list.Add(new JJMMCMGCCEC(this, PJGMCHGLMAD, 615u, null, jGLDNCBICLO));
		}
		return list;
	}

	public GDGMKBINICO()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ~/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void ELGNHCHIAOF(PPKBLAEHNAG NIAMFFAOBJJ)
	{
		NIAMFFAOBJJ.FNHOIPPPNIL("Main/Lobby/LobbyMessageBoard/NewTodayMessage");
	}

	public override void PJGMCHGLMAD()
	{
		if (Singleton<MNHIKANILBN>.Instance.FKDKOJIECEP())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMessageBoardPanel);
			return;
		}
		Singleton<MNHIKANILBN>.Instance.CJGLCIPCDID((int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMessageBoardPanel);
			}
			else
			{
				LoggerHelper.Error("[LobbyMessageBoard]获取留言板当天数据失败，无法打开留言板。");
			}
		});
	}
}
