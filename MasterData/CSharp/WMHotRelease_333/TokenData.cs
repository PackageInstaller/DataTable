public class TokenData : IBattleDataClear
{
	public NodeTextCommandParse.Token TokenType { get; private set; }

	public string Token { get; private set; }

	public void Init(NodeTextCommandParse.Token tokenType, string token)
	{
		TokenType = tokenType;
		Token = token;
	}

	public void Clear()
	{
		TokenType = NodeTextCommandParse.Token.None;
		Token = string.Empty;
	}
}
