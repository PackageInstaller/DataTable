using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class SummonedEnemy : Enemy
{
	public void BGEINBLHMLI(uint CNLGNOEHENM)
	{
		HJNMFGNHLIJ dataById = LKPKEOCIFAI.IONLGBOBMPB.GetDataById(CNLGNOEHENM);
		bornPos = MonoSingleton<ScencePoint>.IMEHFOJFKKB.AMPBIDHIFJI(dataById.IHCHOJFOAAJ);
		transform.localScale = Vector3.one * (float)enemyData.NLEPJEHDPIN;
		transform.position = bornPos.position;
		LoggerHelper.Info("召唤物位置修改" + gameObject.name + "位置" + dataById.IHCHOJFOAAJ);
	}

	public unsafe SummonedEnemy()
	{
		//IL_0004: Expected F4, but got I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(float*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((nint)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void EIKFEPKPLMN()
	{
		base.EIKFEPKPLMN();
		CPBHBBBLMMM<LLKJGIOBBJO>();
	}
}
