using Newtonsoft.Json.Linq;

namespace BlackJack.ProjectU.Common;

public class MailExtParamWrapper
{
	private JObject _0024akA;

	private static string _0024AkA = "ReputationCanExceedLimit";

	private MailExtParamWrapper(JObject p1)
	{
		_0024akA = p1;
	}

	public static MailExtParamWrapper _0024pJb(JObject p1)
	{
		return new MailExtParamWrapper(p1);
	}

	public void _0024PJb()
	{
		_0024akA.Add(_0024AkA, true);
	}

	public bool _0024qJb()
	{
		if (_0024akA.TryGetValue(_0024AkA, out var value))
		{
			return (bool)(JToken)value.ToObject<JValue>();
		}
		return false;
	}
}
