namespace VGame.Model.Network
{
	public interface IMHandler
	{
		ETTask Handle(Entity entity, IMsg actorMsg);

		Type GetRequestType();

		Type GetResponseType();
	}
}
