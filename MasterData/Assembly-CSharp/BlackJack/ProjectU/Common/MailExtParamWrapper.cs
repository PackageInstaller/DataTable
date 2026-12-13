using Newtonsoft.Json.Linq;

namespace BlackJack.ProjectU.Common;

public class MailExtParamWrapper
{
	private JObject _0024iJA;

	private static string _0024IJA = "ReputationCanExceedLimit";

	private MailExtParamWrapper(JObject _1)
	{
		_0024iJA = _1;
	}

	public static MailExtParamWrapper _0024jjb(JObject _1)
	{
		return new MailExtParamWrapper(_1);
	}

	public void _0024Jjb()
	{
		_0024iJA.Add(_0024IJA, true);
	}

	public bool _0024kjb()
	{
		if (_0024iJA.TryGetValue(_0024IJA, out var value))
		{
			return (bool)(JToken)value.ToObject<JValue>();
		}
		return false;
	}
}
