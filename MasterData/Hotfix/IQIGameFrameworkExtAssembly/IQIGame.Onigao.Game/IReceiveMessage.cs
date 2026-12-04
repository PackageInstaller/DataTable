namespace IQIGame.Onigao.Game;

public interface IReceiveMessage : IMessage
{
	void FromPackage(ReceivePackage package);
}
