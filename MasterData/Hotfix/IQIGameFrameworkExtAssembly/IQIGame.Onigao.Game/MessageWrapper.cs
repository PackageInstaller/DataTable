namespace IQIGame.Onigao.Game;

public abstract class MessageWrapper
{
	public delegate void MessageFunction(ISession session, MessageWrapper response);

	protected MessageFunction responseFunction;

	public ISession session { get; private set; }

	internal long SessionGeneration { get; set; }

	public MessageWrapper()
	{
	}

	public void Init(ISession session, MessageFunction responseFunction)
	{
		this.session = session;
		this.responseFunction = responseFunction;
	}

	public abstract int GetMessageId();

	public void Call()
	{
		responseFunction(session, this);
	}

	public virtual void Clear()
	{
		responseFunction = null;
		session = null;
		SessionGeneration = 0L;
	}
}
public class MessageWrapper<T> : MessageWrapper where T : struct, IReceiveMessage
{
	public T message;

	public override int GetMessageId()
	{
		return message.GetMessageId();
	}

	public void FromPackage(ReceivePackage receivePackage)
	{
		message.FromPackage(receivePackage);
	}

	public override void Clear()
	{
		base.Clear();
		message = default;
	}
}
