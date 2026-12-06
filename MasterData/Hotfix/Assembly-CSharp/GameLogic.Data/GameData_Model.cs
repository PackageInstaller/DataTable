using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_Model : DataBase
{
	public int ID;

	public string _actor;

	public string resPath;

	public string sfxMatGroup;

	public string sfxVoiceGroup;

	public string stageAction;

	public string stageAnime;

	public string stageMatMod;

	public int bornDelay;

	public int stageDelay;

	public string replacedReadyAction;

	public string winCloseUp;

	public string winAnim;

	public string winAnimLag;

	public int modelImageDialog;

	public int modelImageExChange;

	public int modelImagePvp;

	public int modelImageClass;

	public int modelImageCharacter;

	public int modelImageGrowup;

	public int modelImageHoldUp;

	public int modelImageView;

	public int modelImageRadio;

	public int modelImageTeam;

	public int modelImageTeam2;

	public int modelImageChangeAvatar;

	public int modelImageClearance;

	public int modelImageMain;

	public int modelImageSuit;

	public int modelImageAwake;

	public int modelImageAvg;

	public string modelImageSelectCharacter;

	public string growupAction;

	public string modelGachaSettingSmall;

	public string modelGachaSettingBig;

	public string actor => Localization.Get(_actor) ?? string.Empty;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		s.Read(array2, 0, 4);
		ID = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_actor = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		resPath = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		sfxMatGroup = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		sfxVoiceGroup = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		stageAction = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		stageAnime = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		stageMatMod = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 4);
		bornDelay = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		stageDelay = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		replacedReadyAction = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		winCloseUp = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array, 0, 2);
		short num10 = BitConverter.ToInt16(array, 0);
		byte[] array12 = new byte[num10 * 2];
		s.Read(array12, 0, num10 * 2);
		winAnim = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array, 0, 2);
		short num11 = BitConverter.ToInt16(array, 0);
		byte[] array13 = new byte[num11 * 2];
		s.Read(array13, 0, num11 * 2);
		winAnimLag = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 4);
		modelImageDialog = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageExChange = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImagePvp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageClass = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageCharacter = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageGrowup = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageHoldUp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageView = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageRadio = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageTeam = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageTeam2 = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageChangeAvatar = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageClearance = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageMain = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageSuit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageAwake = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		modelImageAvg = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num12 = BitConverter.ToInt16(array, 0);
		byte[] array14 = new byte[num12 * 2];
		s.Read(array14, 0, num12 * 2);
		modelImageSelectCharacter = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array, 0, 2);
		short num13 = BitConverter.ToInt16(array, 0);
		byte[] array15 = new byte[num13 * 2];
		s.Read(array15, 0, num13 * 2);
		growupAction = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array, 0, 2);
		short num14 = BitConverter.ToInt16(array, 0);
		byte[] array16 = new byte[num14 * 2];
		s.Read(array16, 0, num14 * 2);
		modelGachaSettingSmall = Encoding.GetEncoding("unicode").GetString(array16, 0, array16.Length);
		s.Read(array, 0, 2);
		short num15 = BitConverter.ToInt16(array, 0);
		byte[] array17 = new byte[num15 * 2];
		s.Read(array17, 0, num15 * 2);
		modelGachaSettingBig = Encoding.GetEncoding("unicode").GetString(array17, 0, array17.Length);
	}
}
