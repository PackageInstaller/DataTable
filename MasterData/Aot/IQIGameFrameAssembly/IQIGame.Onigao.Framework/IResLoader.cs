namespace IQIGame.Onigao.Framework;

public interface IResLoader : IReusableClass
{
	void ReleaseAllRes();

	void Put2Pool();
}
