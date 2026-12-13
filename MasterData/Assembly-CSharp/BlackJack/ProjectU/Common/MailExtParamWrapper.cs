using Newtonsoft.Json.Linq;

namespace BlackJack.ProjectU.Common;

public class MailExtParamWrapper
{
	private JObject _0024fJA;

	private static string _0024FJA = "ReputationCanExceedLimit";

	private MailExtParamWrapper(JObject _1)
	{
		_0024fJA = _1;
	}

	public static MailExtParamWrapper _0024Gjb(JObject _1)
	{
		return new MailExtParamWrapper(_1);
	}

	public void _0024hjb()
	{
		_0024fJA.Add(_0024FJA, true);
	}

	public bool _0024Hjb()
	{
		if (_0024fJA.TryGetValue(_0024FJA, out var value))
		{
			return (bool)(JToken)value.ToObject<JValue>();
		}
		return false;
	}
}
