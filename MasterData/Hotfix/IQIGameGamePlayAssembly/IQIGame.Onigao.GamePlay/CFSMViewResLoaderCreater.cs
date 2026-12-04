using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class CFSMViewResLoaderCreater : ICFSMResLoaderCreater
{
	public ICFSMResLoader CreateLoader()
	{
		return ClassPool.Get<CFSMViewResLoader>();
	}

	public void ReleaseLoader(ICFSMResLoader loader)
	{
		ClassPool.PutAutoType(loader as IReusableClass);
	}
}
