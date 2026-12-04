using System;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class LoginRequesGetBulletinsData : LoginRequestBaseData
{
	public override string methodName => "/client/get_bulletins";
}
