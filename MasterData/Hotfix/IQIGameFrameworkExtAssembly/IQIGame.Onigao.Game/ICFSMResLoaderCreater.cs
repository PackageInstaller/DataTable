namespace IQIGame.Onigao.Game;

public interface ICFSMResLoaderCreater
{
	ICFSMResLoader CreateLoader();

	void ReleaseLoader(ICFSMResLoader loader);
}
