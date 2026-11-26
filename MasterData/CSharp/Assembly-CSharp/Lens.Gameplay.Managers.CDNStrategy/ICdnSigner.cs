namespace Lens.Gameplay.Managers.CDNStrategy;

public interface ICdnSigner
{
	string CreateSign(string post_data, string secret);
}
