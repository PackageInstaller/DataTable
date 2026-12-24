namespace TDM
{
	public class UserInfo : TBufferBase
	{
		public string UserID = "";

		public string NickName = "";

		public string Region = "";

		public int AccountType;

		public UserGender Gender;

		public int Age;

		public int Level;

		public override void WriteTo(TBufferWriter writer)
		{
			int gender = (int)Gender;
			writer.Write(UserID);
			writer.Write(NickName);
			writer.Write(Region);
			writer.Write(AccountType);
			writer.Write(gender);
			writer.Write(Age);
			writer.Write(Level);
		}

		public override void ReadFrom(TBufferReader reader)
		{
			int v = 0;
			reader.Read(ref UserID);
			reader.Read(ref NickName);
			reader.Read(ref Region);
			reader.Read(ref AccountType);
			reader.Read(ref v);
			reader.Read(ref Age);
			reader.Read(ref Level);
			Gender = (UserGender)v;
		}
	}
}
