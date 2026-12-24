public class AkSoundEngine
{
	public delegate ulong GameObjectHashFunction(GameObject gameObject);

	private const string AkGameObjTypeString = "AkGameObj, AK.Wwise.Unity.MonoBehaviour";

	private static readonly HashSet<ulong> RegisteredGameObjects = new HashSet<ulong>();

	public const int AK_SIMD_ALIGNMENT = 16;

	public const int AK_BUFFER_ALIGNMENT = 16;

	public const int AK_MAX_PATH = 260;

	public const int AK_BANK_PLATFORM_DATA_ALIGNMENT = 16;

	public const string AK_OSCHAR_FMT = "%s";

	public const uint AK_INVALID_PLUGINID = uint.MaxValue;

	public const ulong AK_INVALID_GAME_OBJECT = ulong.MaxValue;

	public const uint AK_INVALID_UNIQUE_ID = 0u;

	public const uint AK_INVALID_RTPC_ID = 0u;

	public const uint AK_INVALID_LISTENER_INDEX = uint.MaxValue;

	public const uint AK_INVALID_PLAYING_ID = 0u;

	public const uint AK_DEFAULT_SWITCH_STATE = 0u;

	public const int AK_INVALID_POOL_ID = -1;

	public const int AK_DEFAULT_POOL_ID = -1;

	public const uint AK_INVALID_AUX_ID = 0u;

	public const uint AK_INVALID_FILE_ID = uint.MaxValue;

	public const uint AK_INVALID_DEVICE_ID = uint.MaxValue;

	public const uint AK_INVALID_BANK_ID = 0u;

	public const uint AK_FALLBACK_ARGUMENTVALUE_ID = 0u;

	public const uint AK_INVALID_CHANNELMASK = 0u;

	public const uint AK_INVALID_OUTPUT_DEVICE_ID = 0u;

	public const uint AK_MIXER_FX_SLOT = uint.MaxValue;

	public const ulong AK_DEFAULT_LISTENER_OBJ = 0uL;

	public const uint AK_DEFAULT_PRIORITY = 50u;

	public const uint AK_MIN_PRIORITY = 0u;

	public const uint AK_MAX_PRIORITY = 100u;

	public const uint AK_DEFAULT_BANK_IO_PRIORITY = 50u;

	public const double AK_DEFAULT_BANK_THROUGHPUT = 1048.576;

	public const uint AKCOMPANYID_AUDIOKINETIC = 0u;

	public const uint AK_LISTENERS_MASK_ALL = uint.MaxValue;

	public const int NULL = 0;

	public const int AKCURVEINTERPOLATION_NUM_STORAGE_BIT = 5;

	public const int AK_MAX_LANGUAGE_NAME_SIZE = 32;

	public const int AKCOMPANYID_PLUGINDEV_MIN = 64;

	public const int AKCOMPANYID_PLUGINDEV_MAX = 255;

	public const int AKCOMPANYID_AUDIOKINETIC_EXTERNAL = 1;

	public const int AKCOMPANYID_MCDSP = 256;

	public const int AKCOMPANYID_WAVEARTS = 257;

	public const int AKCOMPANYID_PHONETICARTS = 258;

	public const int AKCOMPANYID_IZOTOPE = 259;

	public const int AKCOMPANYID_CRANKCASEAUDIO = 261;

	public const int AKCOMPANYID_IOSONO = 262;

	public const int AKCOMPANYID_AUROTECHNOLOGIES = 263;

	public const int AKCOMPANYID_DOLBY = 264;

	public const int AKCOMPANYID_TWOBIGEARS = 265;

	public const int AKCOMPANYID_OCULUS = 266;

	public const int AKCOMPANYID_BLUERIPPLESOUND = 267;

	public const int AKCOMPANYID_ENZIEN = 268;

	public const int AKCOMPANYID_KROTOS = 269;

	public const int AKCOMPANYID_NURULIZE = 270;

	public const int AKCOMPANYID_SUPERPOWERED = 271;

	public const int AKCOMPANYID_GOOGLE = 272;

	public const int AKCOMPANYID_VISISONICS = 277;

	public const int AKCODECID_BANK = 0;

	public const int AKCODECID_PCM = 1;

	public const int AKCODECID_ADPCM = 2;

	public const int AKCODECID_XMA = 3;

	public const int AKCODECID_VORBIS = 4;

	public const int AKCODECID_WIIADPCM = 5;

	public const int AKCODECID_PCMEX = 7;

	public const int AKCODECID_EXTERNAL_SOURCE = 8;

	public const int AKCODECID_XWMA = 9;

	public const int AKCODECID_FILE_PACKAGE = 11;

	public const int AKCODECID_ATRAC9 = 12;

	public const int AKCODECID_VAG = 13;

	public const int AKCODECID_PROFILERCAPTURE = 14;

	public const int AKCODECID_ANALYSISFILE = 15;

	public const int AKCODECID_MIDI = 16;

	public const int AKCODECID_OPUSNX = 17;

	public const int AKCODECID_CAF = 18;

	public const int AKCODECID_AKOPUS = 19;

	public const int AKCODECID_AKOPUS_WEM = 20;

	public const int AKCODECID_MEMORYMGR_DUMP = 21;

	public const int AKCODECID_SONY360 = 22;

	public const int AKCODECID_BANK_EVENT = 30;

	public const int AKCODECID_BANK_BUS = 31;

	public const int AKPLUGINID_METER = 129;

	public const int AKPLUGINID_RECORDER = 132;

	public const int AKPLUGINID_IMPACTER = 184;

	public const int AKPLUGINID_SYSTEM_OUTPUT_META = 900;

	public const int AKPLUGINID_AUDIO_OBJECT_ATTENUATION_META = 901;

	public const int AKPLUGINID_AUDIO_OBJECT_PRIORITY_META = 902;

	public const int AKEXTENSIONID_SPATIALAUDIO = 800;

	public const int AKEXTENSIONID_INTERACTIVEMUSIC = 801;

	public const int AKEXTENSIONID_MIDIDEVICEMGR = 802;

	public const int AK_WAVE_FORMAT_VAG = 65531;

	public const int AK_WAVE_FORMAT_AT9 = 65532;

	public const int AK_WAVE_FORMAT_VORBIS = 65535;

	public const int AK_WAVE_FORMAT_OPUSNX = 12345;

	public const int AK_WAVE_FORMAT_OPUS = 12352;

	public const int AK_WAVE_FORMAT_OPUS_WEM = 12353;

	public const int WAVE_FORMAT_XMA2 = 358;

	public const int AK_PANNER_NUM_STORAGE_BITS = 3;

	public const int AK_POSSOURCE_NUM_STORAGE_BITS = 3;

	public const int AK_SPAT_NUM_STORAGE_BITS = 3;

	public const int AK_MAX_BITS_METERING_FLAGS = 5;

	public const bool AK_ASYNC_OPEN_DEFAULT = false;

	public const int AK_COMM_DEFAULT_DISCOVERY_PORT = 24024;

	public const double AK_DEFAULT_LISTENER_POSITION_X = 0.0;

	public const double AK_DEFAULT_LISTENER_POSITION_Y = 0.0;

	public const double AK_DEFAULT_LISTENER_POSITION_Z = 0.0;

	public const double AK_DEFAULT_LISTENER_FRONT_X = 0.0;

	public const double AK_DEFAULT_LISTENER_FRONT_Y = 0.0;

	public const double AK_DEFAULT_LISTENER_FRONT_Z = 1.0;

	public const double AK_DEFAULT_TOP_X = 0.0;

	public const double AK_DEFAULT_TOP_Y = 1.0;

	public const double AK_DEFAULT_TOP_Z = 0.0;

	public const double AK_SA_EPSILON = 0.001;

	public const double AK_SA_DIFFRACTION_EPSILON = 0.002;

	public const double AK_SA_PLANE_THICKNESS = 0.01;

	public const double AK_SA_MIN_ENVIRONMENT_ABSORPTION = 0.01;

	public const double AK_SA_MIN_ENVIRONMENT_SURFACE_AREA = 1.0;

	public const int AK_MIDI_EVENT_TYPE_INVALID = 0;

	public const int AK_MIDI_EVENT_TYPE_NOTE_OFF = 128;

	public const int AK_MIDI_EVENT_TYPE_NOTE_ON = 144;

	public const int AK_MIDI_EVENT_TYPE_NOTE_AFTERTOUCH = 160;

	public const int AK_MIDI_EVENT_TYPE_CONTROLLER = 176;

	public const int AK_MIDI_EVENT_TYPE_PROGRAM_CHANGE = 192;

	public const int AK_MIDI_EVENT_TYPE_CHANNEL_AFTERTOUCH = 208;

	public const int AK_MIDI_EVENT_TYPE_PITCH_BEND = 224;

	public const int AK_MIDI_EVENT_TYPE_SYSEX = 240;

	public const int AK_MIDI_EVENT_TYPE_ESCAPE = 247;

	public const int AK_MIDI_EVENT_TYPE_WWISE_CMD = 254;

	public const int AK_MIDI_EVENT_TYPE_META = 255;

	public const int AK_MIDI_CC_BANK_SELECT_COARSE = 0;

	public const int AK_MIDI_CC_MOD_WHEEL_COARSE = 1;

	public const int AK_MIDI_CC_BREATH_CTRL_COARSE = 2;

	public const int AK_MIDI_CC_CTRL_3_COARSE = 3;

	public const int AK_MIDI_CC_FOOT_PEDAL_COARSE = 4;

	public const int AK_MIDI_CC_PORTAMENTO_COARSE = 5;

	public const int AK_MIDI_CC_DATA_ENTRY_COARSE = 6;

	public const int AK_MIDI_CC_VOLUME_COARSE = 7;

	public const int AK_MIDI_CC_BALANCE_COARSE = 8;

	public const int AK_MIDI_CC_CTRL_9_COARSE = 9;

	public const int AK_MIDI_CC_PAN_POSITION_COARSE = 10;

	public const int AK_MIDI_CC_EXPRESSION_COARSE = 11;

	public const int AK_MIDI_CC_EFFECT_CTRL_1_COARSE = 12;

	public const int AK_MIDI_CC_EFFECT_CTRL_2_COARSE = 13;

	public const int AK_MIDI_CC_CTRL_14_COARSE = 14;

	public const int AK_MIDI_CC_CTRL_15_COARSE = 15;

	public const int AK_MIDI_CC_GEN_SLIDER_1 = 16;

	public const int AK_MIDI_CC_GEN_SLIDER_2 = 17;

	public const int AK_MIDI_CC_GEN_SLIDER_3 = 18;

	public const int AK_MIDI_CC_GEN_SLIDER_4 = 19;

	public const int AK_MIDI_CC_CTRL_20_COARSE = 20;

	public const int AK_MIDI_CC_CTRL_21_COARSE = 21;

	public const int AK_MIDI_CC_CTRL_22_COARSE = 22;

	public const int AK_MIDI_CC_CTRL_23_COARSE = 23;

	public const int AK_MIDI_CC_CTRL_24_COARSE = 24;

	public const int AK_MIDI_CC_CTRL_25_COARSE = 25;

	public const int AK_MIDI_CC_CTRL_26_COARSE = 26;

	public const int AK_MIDI_CC_CTRL_27_COARSE = 27;

	public const int AK_MIDI_CC_CTRL_28_COARSE = 28;

	public const int AK_MIDI_CC_CTRL_29_COARSE = 29;

	public const int AK_MIDI_CC_CTRL_30_COARSE = 30;

	public const int AK_MIDI_CC_CTRL_31_COARSE = 31;

	public const int AK_MIDI_CC_BANK_SELECT_FINE = 32;

	public const int AK_MIDI_CC_MOD_WHEEL_FINE = 33;

	public const int AK_MIDI_CC_BREATH_CTRL_FINE = 34;

	public const int AK_MIDI_CC_CTRL_3_FINE = 35;

	public const int AK_MIDI_CC_FOOT_PEDAL_FINE = 36;

	public const int AK_MIDI_CC_PORTAMENTO_FINE = 37;

	public const int AK_MIDI_CC_DATA_ENTRY_FINE = 38;

	public const int AK_MIDI_CC_VOLUME_FINE = 39;

	public const int AK_MIDI_CC_BALANCE_FINE = 40;

	public const int AK_MIDI_CC_CTRL_9_FINE = 41;

	public const int AK_MIDI_CC_PAN_POSITION_FINE = 42;

	public const int AK_MIDI_CC_EXPRESSION_FINE = 43;

	public const int AK_MIDI_CC_EFFECT_CTRL_1_FINE = 44;

	public const int AK_MIDI_CC_EFFECT_CTRL_2_FINE = 45;

	public const int AK_MIDI_CC_CTRL_14_FINE = 46;

	public const int AK_MIDI_CC_CTRL_15_FINE = 47;

	public const int AK_MIDI_CC_CTRL_20_FINE = 52;

	public const int AK_MIDI_CC_CTRL_21_FINE = 53;

	public const int AK_MIDI_CC_CTRL_22_FINE = 54;

	public const int AK_MIDI_CC_CTRL_23_FINE = 55;

	public const int AK_MIDI_CC_CTRL_24_FINE = 56;

	public const int AK_MIDI_CC_CTRL_25_FINE = 57;

	public const int AK_MIDI_CC_CTRL_26_FINE = 58;

	public const int AK_MIDI_CC_CTRL_27_FINE = 59;

	public const int AK_MIDI_CC_CTRL_28_FINE = 60;

	public const int AK_MIDI_CC_CTRL_29_FINE = 61;

	public const int AK_MIDI_CC_CTRL_30_FINE = 62;

	public const int AK_MIDI_CC_CTRL_31_FINE = 63;

	public const int AK_MIDI_CC_HOLD_PEDAL = 64;

	public const int AK_MIDI_CC_PORTAMENTO_ON_OFF = 65;

	public const int AK_MIDI_CC_SUSTENUTO_PEDAL = 66;

	public const int AK_MIDI_CC_SOFT_PEDAL = 67;

	public const int AK_MIDI_CC_LEGATO_PEDAL = 68;

	public const int AK_MIDI_CC_HOLD_PEDAL_2 = 69;

	public const int AK_MIDI_CC_SOUND_VARIATION = 70;

	public const int AK_MIDI_CC_SOUND_TIMBRE = 71;

	public const int AK_MIDI_CC_SOUND_RELEASE_TIME = 72;

	public const int AK_MIDI_CC_SOUND_ATTACK_TIME = 73;

	public const int AK_MIDI_CC_SOUND_BRIGHTNESS = 74;

	public const int AK_MIDI_CC_SOUND_CTRL_6 = 75;

	public const int AK_MIDI_CC_SOUND_CTRL_7 = 76;

	public const int AK_MIDI_CC_SOUND_CTRL_8 = 77;

	public const int AK_MIDI_CC_SOUND_CTRL_9 = 78;

	public const int AK_MIDI_CC_SOUND_CTRL_10 = 79;

	public const int AK_MIDI_CC_GENERAL_BUTTON_1 = 80;

	public const int AK_MIDI_CC_GENERAL_BUTTON_2 = 81;

	public const int AK_MIDI_CC_GENERAL_BUTTON_3 = 82;

	public const int AK_MIDI_CC_GENERAL_BUTTON_4 = 83;

	public const int AK_MIDI_CC_REVERB_LEVEL = 91;

	public const int AK_MIDI_CC_TREMOLO_LEVEL = 92;

	public const int AK_MIDI_CC_CHORUS_LEVEL = 93;

	public const int AK_MIDI_CC_CELESTE_LEVEL = 94;

	public const int AK_MIDI_CC_PHASER_LEVEL = 95;

	public const int AK_MIDI_CC_DATA_BUTTON_P1 = 96;

	public const int AK_MIDI_CC_DATA_BUTTON_M1 = 97;

	public const int AK_MIDI_CC_NON_REGISTER_COARSE = 98;

	public const int AK_MIDI_CC_NON_REGISTER_FINE = 99;

	public const int AK_MIDI_CC_ALL_SOUND_OFF = 120;

	public const int AK_MIDI_CC_ALL_CONTROLLERS_OFF = 121;

	public const int AK_MIDI_CC_LOCAL_KEYBOARD = 122;

	public const int AK_MIDI_CC_ALL_NOTES_OFF = 123;

	public const int AK_MIDI_CC_OMNI_MODE_OFF = 124;

	public const int AK_MIDI_CC_OMNI_MODE_ON = 125;

	public const int AK_MIDI_CC_OMNI_MONOPHONIC_ON = 126;

	public const int AK_MIDI_CC_OMNI_POLYPHONIC_ON = 127;

	public const int AK_MIDI_WWISE_CMD_PLAY = 0;

	public const int AK_MIDI_WWISE_CMD_STOP = 1;

	public const int AK_MIDI_WWISE_CMD_PAUSE = 2;

	public const int AK_MIDI_WWISE_CMD_RESUME = 3;

	public const int AK_MIDI_WWISE_CMD_SEEK_MS = 4;

	public const int AK_MIDI_WWISE_CMD_SEEK_SAMPLES = 5;

	public const int AK_SPEAKER_FRONT_LEFT = 1;

	public const int AK_SPEAKER_FRONT_RIGHT = 2;

	public const int AK_SPEAKER_FRONT_CENTER = 4;

	public const int AK_SPEAKER_LOW_FREQUENCY = 8;

	public const int AK_SPEAKER_BACK_LEFT = 16;

	public const int AK_SPEAKER_BACK_RIGHT = 32;

	public const int AK_SPEAKER_BACK_CENTER = 256;

	public const int AK_SPEAKER_SIDE_LEFT = 512;

	public const int AK_SPEAKER_SIDE_RIGHT = 1024;

	public const int AK_SPEAKER_TOP = 2048;

	public const int AK_SPEAKER_HEIGHT_FRONT_LEFT = 4096;

	public const int AK_SPEAKER_HEIGHT_FRONT_CENTER = 8192;

	public const int AK_SPEAKER_HEIGHT_FRONT_RIGHT = 16384;

	public const int AK_SPEAKER_HEIGHT_BACK_LEFT = 32768;

	public const int AK_SPEAKER_HEIGHT_BACK_CENTER = 65536;

	public const int AK_SPEAKER_HEIGHT_BACK_RIGHT = 131072;

	public const int AK_SPEAKER_SETUP_MONO = 4;

	public const int AK_SPEAKER_SETUP_0POINT1 = 8;

	public const int AK_SPEAKER_SETUP_1POINT1 = 12;

	public const int AK_SPEAKER_SETUP_STEREO = 3;

	public const int AK_SPEAKER_SETUP_2POINT1 = 11;

	public const int AK_SPEAKER_SETUP_3STEREO = 7;

	public const int AK_SPEAKER_SETUP_3POINT1 = 15;

	public const int AK_SPEAKER_SETUP_4 = 1539;

	public const int AK_SPEAKER_SETUP_4POINT1 = 1547;

	public const int AK_SPEAKER_SETUP_5 = 1543;

	public const int AK_SPEAKER_SETUP_5POINT1 = 1551;

	public const int AK_SPEAKER_SETUP_6 = 1587;

	public const int AK_SPEAKER_SETUP_6POINT1 = 1595;

	public const int AK_SPEAKER_SETUP_7 = 1591;

	public const int AK_SPEAKER_SETUP_7POINT1 = 1599;

	public const int AK_SPEAKER_SETUP_SURROUND = 259;

	public const int AK_SPEAKER_SETUP_DPL2 = 1539;

	public const int AK_SPEAKER_SETUP_HEIGHT_2 = 20480;

	public const int AK_SPEAKER_SETUP_HEIGHT_4 = 184320;

	public const int AK_SPEAKER_SETUP_HEIGHT_5 = 192512;

	public const int AK_SPEAKER_SETUP_HEIGHT_ALL = 258048;

	public const int AK_SPEAKER_SETUP_HEIGHT_4_TOP = 186368;

	public const int AK_SPEAKER_SETUP_HEIGHT_5_TOP = 194560;

	public const int AK_SPEAKER_SETUP_AURO_222 = 22019;

	public const int AK_SPEAKER_SETUP_AURO_8 = 185859;

	public const int AK_SPEAKER_SETUP_AURO_9 = 185863;

	public const int AK_SPEAKER_SETUP_AURO_9POINT1 = 185871;

	public const int AK_SPEAKER_SETUP_AURO_10 = 187911;

	public const int AK_SPEAKER_SETUP_AURO_10POINT1 = 187919;

	public const int AK_SPEAKER_SETUP_AURO_11 = 196103;

	public const int AK_SPEAKER_SETUP_AURO_11POINT1 = 196111;

	public const int AK_SPEAKER_SETUP_AURO_11_740 = 185911;

	public const int AK_SPEAKER_SETUP_AURO_11POINT1_740 = 185919;

	public const int AK_SPEAKER_SETUP_AURO_13_751 = 196151;

	public const int AK_SPEAKER_SETUP_AURO_13POINT1_751 = 196159;

	public const int AK_SPEAKER_SETUP_DOLBY_5_0_2 = 22023;

	public const int AK_SPEAKER_SETUP_DOLBY_5_1_2 = 22031;

	public const int AK_SPEAKER_SETUP_DOLBY_6_0_2 = 22067;

	public const int AK_SPEAKER_SETUP_DOLBY_6_1_2 = 22075;

	public const int AK_SPEAKER_SETUP_DOLBY_6_0_4 = 185907;

	public const int AK_SPEAKER_SETUP_DOLBY_6_1_4 = 185915;

	public const int AK_SPEAKER_SETUP_DOLBY_7_0_2 = 22071;

	public const int AK_SPEAKER_SETUP_DOLBY_7_1_2 = 22079;

	public const int AK_SPEAKER_SETUP_DOLBY_7_0_4 = 185911;

	public const int AK_SPEAKER_SETUP_DOLBY_7_1_4 = 185919;

	public const int AK_SPEAKER_SETUP_ALL_SPEAKERS = 261951;

	public const int AK_IDX_SETUP_FRONT_LEFT = 0;

	public const int AK_IDX_SETUP_FRONT_RIGHT = 1;

	public const int AK_IDX_SETUP_CENTER = 2;

	public const int AK_IDX_SETUP_NOCENTER_BACK_LEFT = 2;

	public const int AK_IDX_SETUP_NOCENTER_BACK_RIGHT = 3;

	public const int AK_IDX_SETUP_NOCENTER_SIDE_LEFT = 4;

	public const int AK_IDX_SETUP_NOCENTER_SIDE_RIGHT = 5;

	public const int AK_IDX_SETUP_WITHCENTER_BACK_LEFT = 3;

	public const int AK_IDX_SETUP_WITHCENTER_BACK_RIGHT = 4;

	public const int AK_IDX_SETUP_WITHCENTER_SIDE_LEFT = 5;

	public const int AK_IDX_SETUP_WITHCENTER_SIDE_RIGHT = 6;

	public const int AK_IDX_SETUP_WITHCENTER_HEIGHT_FRONT_LEFT = 7;

	public const int AK_IDX_SETUP_WITHCENTER_HEIGHT_FRONT_RIGHT = 8;

	public const int AK_IDX_SETUP_WITHCENTER_HEIGHT_BACK_LEFT = 9;

	public const int AK_IDX_SETUP_WITHCENTER_HEIGHT_BACK_RIGHT = 10;

	public const int AK_IDX_SETUP_0_LFE = 0;

	public const int AK_IDX_SETUP_1_CENTER = 0;

	public const int AK_IDX_SETUP_1_LFE = 1;

	public const int AK_IDX_SETUP_2_LEFT = 0;

	public const int AK_IDX_SETUP_2_RIGHT = 1;

	public const int AK_IDX_SETUP_2_LFE = 2;

	public const int AK_IDX_SETUP_3_LEFT = 0;

	public const int AK_IDX_SETUP_3_RIGHT = 1;

	public const int AK_IDX_SETUP_3_CENTER = 2;

	public const int AK_IDX_SETUP_3_LFE = 3;

	public const int AK_IDX_SETUP_4_FRONTLEFT = 0;

	public const int AK_IDX_SETUP_4_FRONTRIGHT = 1;

	public const int AK_IDX_SETUP_4_REARLEFT = 2;

	public const int AK_IDX_SETUP_4_REARRIGHT = 3;

	public const int AK_IDX_SETUP_4_LFE = 4;

	public const int AK_IDX_SETUP_5_FRONTLEFT = 0;

	public const int AK_IDX_SETUP_5_FRONTRIGHT = 1;

	public const int AK_IDX_SETUP_5_CENTER = 2;

	public const int AK_IDX_SETUP_5_REARLEFT = 3;

	public const int AK_IDX_SETUP_5_REARRIGHT = 4;

	public const int AK_IDX_SETUP_5_LFE = 5;

	public const int AK_IDX_SETUP_6_FRONTLEFT = 0;

	public const int AK_IDX_SETUP_6_FRONTRIGHT = 1;

	public const int AK_IDX_SETUP_6_REARLEFT = 2;

	public const int AK_IDX_SETUP_6_REARRIGHT = 3;

	public const int AK_IDX_SETUP_6_SIDELEFT = 4;

	public const int AK_IDX_SETUP_6_SIDERIGHT = 5;

	public const int AK_IDX_SETUP_6_LFE = 6;

	public const int AK_IDX_SETUP_7_FRONTLEFT = 0;

	public const int AK_IDX_SETUP_7_FRONTRIGHT = 1;

	public const int AK_IDX_SETUP_7_CENTER = 2;

	public const int AK_IDX_SETUP_7_REARLEFT = 3;

	public const int AK_IDX_SETUP_7_REARRIGHT = 4;

	public const int AK_IDX_SETUP_7_SIDELEFT = 5;

	public const int AK_IDX_SETUP_7_SIDERIGHT = 6;

	public const int AK_IDX_SETUP_7_LFE = 7;

	public const int AK_SPEAKER_SETUP_0_1 = 8;

	public const int AK_SPEAKER_SETUP_1_0_CENTER = 4;

	public const int AK_SPEAKER_SETUP_1_1_CENTER = 12;

	public const int AK_SPEAKER_SETUP_2_0 = 3;

	public const int AK_SPEAKER_SETUP_2_1 = 11;

	public const int AK_SPEAKER_SETUP_3_0 = 7;

	public const int AK_SPEAKER_SETUP_3_1 = 15;

	public const int AK_SPEAKER_SETUP_FRONT = 7;

	public const int AK_SPEAKER_SETUP_4_0 = 1539;

	public const int AK_SPEAKER_SETUP_4_1 = 1547;

	public const int AK_SPEAKER_SETUP_5_0 = 1543;

	public const int AK_SPEAKER_SETUP_5_1 = 1551;

	public const int AK_SPEAKER_SETUP_6_0 = 1587;

	public const int AK_SPEAKER_SETUP_6_1 = 1595;

	public const int AK_SPEAKER_SETUP_7_0 = 1591;

	public const int AK_SPEAKER_SETUP_7_1 = 1599;

	public const int AK_SPEAKER_SETUP_DEFAULT_PLANE = 1599;

	public const int AK_SUPPORTED_STANDARD_CHANNEL_MASK = 261951;

	public const int AK_STANDARD_MAX_NUM_CHANNELS = 8;

	public const int AK_MAX_AMBISONICS_ORDER = 5;

	public const int AK_MAX_NUM_TEXTURE = 4;

	public const int AK_MAX_REFLECT_ORDER = 4;

	public const int AK_MAX_REFLECTION_PATH_LENGTH = 8;

	public const int AK_STOCHASTIC_RESERVE_LENGTH = 8;

	public const int AK_MAX_SOUND_PROPAGATION_DEPTH = 8;

	public const int AK_MAX_SOUND_PROPAGATION_WIDTH = 8;

	public const double AK_SA_DIFFRACTION_DOT_EPSILON = 2E-06;

	public const double AK_DEFAULT_GEOMETRY_POSITION_X = 0.0;

	public const double AK_DEFAULT_GEOMETRY_POSITION_Y = 0.0;

	public const double AK_DEFAULT_GEOMETRY_POSITION_Z = 0.0;

	public const double AK_DEFAULT_GEOMETRY_FRONT_X = 0.0;

	public const double AK_DEFAULT_GEOMETRY_FRONT_Y = 0.0;

	public const double AK_DEFAULT_GEOMETRY_FRONT_Z = 1.0;

	public const double AK_DEFAULT_GEOMETRY_TOP_X = 0.0;

	public const double AK_DEFAULT_GEOMETRY_TOP_Y = 1.0;

	public const double AK_DEFAULT_GEOMETRY_TOP_Z = 0.0;

	private static GameObjectHashFunction gameObjectHash = InternalGameObjectHash;

	public const string Deprecation_2018_1_2 = "This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.";

	public const string Deprecation_2018_1_6 = "This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.";

	public const string Deprecation_2019_2_0 = "This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.";

	public const string Deprecation_2019_2_2 = "This functionality is deprecated as of Wwise v2019.2.2 and will be removed in a future release.";

	public const string Deprecation_2021_1_0 = "This functionality is deprecated as of Wwise v2021.1.0 and will be removed in a future release.";

	public const string Deprecation_2022_1_0 = "This functionality is deprecated as of Wwise v2022.1.0 and will be removed in a future release.";

	public const string Deprecation_2023_1_0 = "This functionality is deprecated as of Wwise v2023.1.0 and will be removed in a future release.";

	public const uint AK_PENDING_EVENT_LOAD_ID = uint.MaxValue;

	public static uint AK_INVALID_SHARE_SET_ID => AkSoundEnginePINVOKE.CSharp_AK_INVALID_SHARE_SET_ID_get();

	public static uint AK_INVALID_PIPELINE_ID => AkSoundEnginePINVOKE.CSharp_AK_INVALID_PIPELINE_ID_get();

	public static ulong AK_INVALID_AUDIO_OBJECT_ID => AkSoundEnginePINVOKE.CSharp_AK_INVALID_AUDIO_OBJECT_ID_get();

	public static uint AK_SOUNDBANK_VERSION => AkSoundEnginePINVOKE.CSharp_AK_SOUNDBANK_VERSION_get();

	public static uint AkJobType_Generic => AkSoundEnginePINVOKE.CSharp_AkJobType_Generic_get();

	public static uint AkJobType_AudioProcessing => AkSoundEnginePINVOKE.CSharp_AkJobType_AudioProcessing_get();

	public static uint AkJobType_SpatialAudio => AkSoundEnginePINVOKE.CSharp_AkJobType_SpatialAudio_get();

	public static uint AK_NUM_JOB_TYPES => AkSoundEnginePINVOKE.CSharp_AK_NUM_JOB_TYPES_get();

	public static ushort AK_INT => AkSoundEnginePINVOKE.CSharp_AK_INT_get();

	public static ushort AK_FLOAT => AkSoundEnginePINVOKE.CSharp_AK_FLOAT_get();

	public static byte AK_INTERLEAVED => AkSoundEnginePINVOKE.CSharp_AK_INTERLEAVED_get();

	public static byte AK_NONINTERLEAVED => AkSoundEnginePINVOKE.CSharp_AK_NONINTERLEAVED_get();

	public static uint AK_LE_NATIVE_BITSPERSAMPLE => AkSoundEnginePINVOKE.CSharp_AK_LE_NATIVE_BITSPERSAMPLE_get();

	public static uint AK_LE_NATIVE_SAMPLETYPE => AkSoundEnginePINVOKE.CSharp_AK_LE_NATIVE_SAMPLETYPE_get();

	public static uint AK_LE_NATIVE_INTERLEAVE => AkSoundEnginePINVOKE.CSharp_AK_LE_NATIVE_INTERLEAVE_get();

	public static byte AK_INVALID_MIDI_CHANNEL => AkSoundEnginePINVOKE.CSharp_AK_INVALID_MIDI_CHANNEL_get();

	public static byte AK_INVALID_MIDI_NOTE => AkSoundEnginePINVOKE.CSharp_AK_INVALID_MIDI_NOTE_get();

	public static uint kDefaultDiffractionMaxEdges => AkSoundEnginePINVOKE.CSharp_kDefaultDiffractionMaxEdges_get();

	public static uint kDefaultDiffractionMaxPaths => AkSoundEnginePINVOKE.CSharp_kDefaultDiffractionMaxPaths_get();

	public static float kMaxDiffraction => AkSoundEnginePINVOKE.CSharp_kMaxDiffraction_get();

	public static uint kHashListBlockAllocItemCount => AkSoundEnginePINVOKE.CSharp_kHashListBlockAllocItemCount_get();

	public static uint kDiffractionMaxEdges => AkSoundEnginePINVOKE.CSharp_kDiffractionMaxEdges_get();

	public static uint kDiffractionMaxPaths => AkSoundEnginePINVOKE.CSharp_kDiffractionMaxPaths_get();

	public static uint kPortalToPortalDiffractionMaxPaths => AkSoundEnginePINVOKE.CSharp_kPortalToPortalDiffractionMaxPaths_get();

	public static GameObjectHashFunction GameObjectHash
	{
		set
		{
			gameObjectHash = ((value == null) ? new GameObjectHashFunction(InternalGameObjectHash) : value);
		}
	}

	public static string WwiseVersion
	{
		get
		{
			uint majorMinorVersion = GetMajorMinorVersion();
			uint subminorBuildVersion = GetSubminorBuildVersion();
			uint num = majorMinorVersion >> 16;
			uint num2 = majorMinorVersion & 0xFFFF;
			uint num3 = subminorBuildVersion >> 16;
			uint num4 = subminorBuildVersion & 0xFFFF;
			return $"{num}.{num2}.{num3} Build {num4}";
		}
	}

	private static void AutoRegister(GameObject gameObject, ulong id)
	{
		if ((bool)gameObject)
		{
			Type type = Type.GetType("AkGameObj, AK.Wwise.Unity.MonoBehaviour");
			if (gameObject.GetComponent(type) == null)
			{
				gameObject.AddComponent(type);
			}
		}
	}

	private static bool IsInRegisteredList(ulong id)
	{
		return RegisteredGameObjects.Contains(id);
	}

	public static bool IsGameObjectRegistered(GameObject in_gameObject)
	{
		return IsInRegisteredList(GetAkGameObjectID(in_gameObject));
	}

	public static Vector3 ConvertAkVector64ToAkVector(AkVector64 in_)
	{
		return AkSoundEnginePINVOKE.CSharp_ConvertAkVector64ToAkVector(in_);
	}

	public static AkTransform ConvertAkWorldTransformToAkTransform(AkWorldTransform in_)
	{
		return new AkTransform(AkSoundEnginePINVOKE.CSharp_ConvertAkWorldTransformToAkTransform(AkWorldTransform.getCPtr(in_)), cMemoryOwn: true);
	}

	public static AkVector64 ConvertAkVectorToAkVector64(Vector3 in_)
	{
		return AkSoundEnginePINVOKE.CSharp_ConvertAkVectorToAkVector64(in_);
	}

	public static AkWorldTransform ConvertAkTransformToAkWorldTransform(AkTransform in_)
	{
		return new AkWorldTransform(AkSoundEnginePINVOKE.CSharp_ConvertAkTransformToAkWorldTransform(AkTransform.getCPtr(in_)), cMemoryOwn: true);
	}

	public static bool IsBankCodecID(uint in_codecID)
	{
		return AkSoundEnginePINVOKE.CSharp_IsBankCodecID(in_codecID);
	}

	public static uint DynamicSequenceOpen(ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, AkDynamicSequenceType in_eDynamicSequenceType)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_0(in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, (int)in_eDynamicSequenceType);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint DynamicSequenceOpen(ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_1(in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint DynamicSequenceOpen(ulong in_gameObjectID)
	{
		uint num = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_2(in_gameObjectID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static AKRESULT DynamicSequenceClose(uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceClose(in_playingID);
	}

	public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePlay__SWIG_0(in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePlay__SWIG_1(in_playingID, in_uTransitionDuration);
	}

	public static AKRESULT DynamicSequencePlay(uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePlay__SWIG_2(in_playingID);
	}

	public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePause__SWIG_0(in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePause__SWIG_1(in_playingID, in_uTransitionDuration);
	}

	public static AKRESULT DynamicSequencePause(uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePause__SWIG_2(in_playingID);
	}

	public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceResume__SWIG_0(in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceResume__SWIG_1(in_playingID, in_uTransitionDuration);
	}

	public static AKRESULT DynamicSequenceResume(uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceResume__SWIG_2(in_playingID);
	}

	public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceStop__SWIG_0(in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceStop__SWIG_1(in_playingID, in_uTransitionDuration);
	}

	public static AKRESULT DynamicSequenceStop(uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceStop__SWIG_2(in_playingID);
	}

	public static AKRESULT DynamicSequenceBreak(uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceBreak(in_playingID);
	}

	public static AKRESULT Seek(uint in_playingID, int in_iPosition, bool in_bSeekToNearestMarker)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Seek__SWIG_0(in_playingID, in_iPosition, in_bSeekToNearestMarker);
	}

	public static AKRESULT Seek(uint in_playingID, float in_fPercent, bool in_bSeekToNearestMarker)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Seek__SWIG_1(in_playingID, in_fPercent, in_bSeekToNearestMarker);
	}

	public static AKRESULT DynamicSequenceGetPauseTimes(uint in_playingID, out uint out_uTime, out uint out_uDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceGetPauseTimes(in_playingID, out out_uTime, out out_uDuration);
	}

	public static AkPlaylist DynamicSequenceLockPlaylist(uint in_playingID)
	{
		IntPtr intPtr = AkSoundEnginePINVOKE.CSharp_DynamicSequenceLockPlaylist(in_playingID);
		if (!(intPtr == IntPtr.Zero))
		{
			return new AkPlaylist(intPtr, cMemoryOwn: false);
		}
		return null;
	}

	public static AKRESULT DynamicSequenceUnlockPlaylist(uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceUnlockPlaylist(in_playingID);
	}

	public static bool IsInitialized()
	{
		return AkSoundEnginePINVOKE.CSharp_IsInitialized();
	}

	public static AKRESULT GetAudioSettings(AkAudioSettings out_audioSettings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetAudioSettings(AkAudioSettings.getCPtr(out_audioSettings));
	}

	public static AkChannelConfig GetSpeakerConfiguration(ulong in_idOutput)
	{
		return new AkChannelConfig(AkSoundEnginePINVOKE.CSharp_GetSpeakerConfiguration__SWIG_0(in_idOutput), cMemoryOwn: true);
	}

	public static AkChannelConfig GetSpeakerConfiguration()
	{
		return new AkChannelConfig(AkSoundEnginePINVOKE.CSharp_GetSpeakerConfiguration__SWIG_1(), cMemoryOwn: true);
	}

	public static AKRESULT GetOutputDeviceConfiguration(ulong in_idOutput, AkChannelConfig io_channelConfig, Ak3DAudioSinkCapabilities io_capabilities)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetOutputDeviceConfiguration(in_idOutput, AkChannelConfig.getCPtr(io_channelConfig), Ak3DAudioSinkCapabilities.getCPtr(io_capabilities));
	}

	public static AKRESULT GetPanningRule(out int out_ePanningRule, ulong in_idOutput)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPanningRule__SWIG_0(out out_ePanningRule, in_idOutput);
	}

	public static AKRESULT GetPanningRule(out int out_ePanningRule)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPanningRule__SWIG_1(out out_ePanningRule);
	}

	public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule, ulong in_idOutput)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetPanningRule__SWIG_0((int)in_ePanningRule, in_idOutput);
	}

	public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetPanningRule__SWIG_1((int)in_ePanningRule);
	}

	public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, ref uint io_uNumAngles, out float out_fHeightAngle, ulong in_idOutput)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSpeakerAngles__SWIG_0(io_pfSpeakerAngles, ref io_uNumAngles, out out_fHeightAngle, in_idOutput);
	}

	public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, ref uint io_uNumAngles, out float out_fHeightAngle)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSpeakerAngles__SWIG_1(io_pfSpeakerAngles, ref io_uNumAngles, out out_fHeightAngle);
	}

	public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle, ulong in_idOutput)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSpeakerAngles__SWIG_0(in_pfSpeakerAngles, in_uNumAngles, in_fHeightAngle, in_idOutput);
	}

	public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSpeakerAngles__SWIG_1(in_pfSpeakerAngles, in_uNumAngles, in_fHeightAngle);
	}

	public static AKRESULT SetVolumeThreshold(float in_fVolumeThresholdDB)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetVolumeThreshold(in_fVolumeThresholdDB);
	}

	public static AKRESULT SetMaxNumVoicesLimit(ushort in_maxNumberVoices)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMaxNumVoicesLimit(in_maxNumberVoices);
	}

	public static AKRESULT SetJobMgrMaxActiveWorkers(uint in_jobType, uint in_uNewMaxActiveWorkers)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetJobMgrMaxActiveWorkers(in_jobType, in_uNewMaxActiveWorkers);
	}

	public static AKRESULT RenderAudio(bool in_bAllowSyncRender)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RenderAudio__SWIG_0(in_bAllowSyncRender);
	}

	public static AKRESULT RenderAudio()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RenderAudio__SWIG_1();
	}

	public static AKRESULT RegisterPluginDLL(string in_DllName, string in_DllPath)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterPluginDLL__SWIG_0(in_DllName, in_DllPath);
	}

	public static AKRESULT RegisterPluginDLL(string in_DllName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterPluginDLL__SWIG_1(in_DllName);
	}

	public static bool IsPluginRegistered(AkPluginType in_eType, uint in_ulCompanyID, uint in_ulPluginID)
	{
		return AkSoundEnginePINVOKE.CSharp_IsPluginRegistered((int)in_eType, in_ulCompanyID, in_ulPluginID);
	}

	public static uint GetIDFromString(string in_pszString)
	{
		return AkSoundEnginePINVOKE.CSharp_GetIDFromString(in_pszString);
	}

	public static uint PostEvent(uint in_eventID, ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_0(in_eventID, in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer(), in_PlayingID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(uint in_eventID, ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_1(in_eventID, in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer());
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(uint in_eventID, ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_2(in_eventID, in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(uint in_eventID, ulong in_gameObjectID)
	{
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_3(in_eventID, in_gameObjectID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_4(in_pszEventName, in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer(), in_PlayingID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_5(in_pszEventName, in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer());
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_6(in_pszEventName, in_gameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID)
	{
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_7(in_pszEventName, in_gameObjectID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_0(in_eventID, (int)in_ActionType, in_gameObjectID, in_uTransitionDuration, (int)in_eFadeCurve, in_PlayingID);
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_1(in_eventID, (int)in_ActionType, in_gameObjectID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_2(in_eventID, (int)in_ActionType, in_gameObjectID, in_uTransitionDuration);
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_3(in_eventID, (int)in_ActionType, in_gameObjectID);
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_4(in_eventID, (int)in_ActionType);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_5(in_pszEventName, (int)in_ActionType, in_gameObjectID, in_uTransitionDuration, (int)in_eFadeCurve, in_PlayingID);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_6(in_pszEventName, (int)in_ActionType, in_gameObjectID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_7(in_pszEventName, (int)in_ActionType, in_gameObjectID, in_uTransitionDuration);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_8(in_pszEventName, (int)in_ActionType, in_gameObjectID);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_9(in_pszEventName, (int)in_ActionType);
	}

	public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_playingID)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostMIDIOnEvent__SWIG_0(in_eventID, in_gameObjectID, in_pPosts.GetBuffer(), in_uNumPosts, in_bAbsoluteOffsets, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_playingID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostMIDIOnEvent__SWIG_1(in_eventID, in_gameObjectID, in_pPosts.GetBuffer(), in_uNumPosts, in_bAbsoluteOffsets, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts, bool in_bAbsoluteOffsets)
	{
		uint num = AkSoundEnginePINVOKE.CSharp_PostMIDIOnEvent__SWIG_2(in_eventID, in_gameObjectID, in_pPosts.GetBuffer(), in_uNumPosts, in_bAbsoluteOffsets);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts)
	{
		uint num = AkSoundEnginePINVOKE.CSharp_PostMIDIOnEvent__SWIG_3(in_eventID, in_gameObjectID, in_pPosts.GetBuffer(), in_uNumPosts);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static AKRESULT StopMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_0(in_eventID, in_gameObjectID, in_playingID);
	}

	public static AKRESULT StopMIDIOnEvent(uint in_eventID, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_1(in_eventID, in_gameObjectID);
	}

	public static AKRESULT StopMIDIOnEvent(uint in_eventID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_2(in_eventID);
	}

	public static AKRESULT StopMIDIOnEvent()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_3();
	}

	public static AKRESULT PinEventInStreamCache(uint in_eventID, sbyte in_uActivePriority, sbyte in_uInactivePriority)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PinEventInStreamCache__SWIG_0(in_eventID, in_uActivePriority, in_uInactivePriority);
	}

	public static AKRESULT PinEventInStreamCache(string in_pszEventName, sbyte in_uActivePriority, sbyte in_uInactivePriority)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PinEventInStreamCache__SWIG_1(in_pszEventName, in_uActivePriority, in_uInactivePriority);
	}

	public static AKRESULT UnpinEventInStreamCache(uint in_eventID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnpinEventInStreamCache__SWIG_0(in_eventID);
	}

	public static AKRESULT UnpinEventInStreamCache(string in_pszEventName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnpinEventInStreamCache__SWIG_1(in_pszEventName);
	}

	public static AKRESULT GetBufferStatusForPinnedEvent(uint in_eventID, out float out_fPercentBuffered, out int out_bCachePinnedMemoryFull)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetBufferStatusForPinnedEvent__SWIG_0(in_eventID, out out_fPercentBuffered, out out_bCachePinnedMemoryFull);
	}

	public static AKRESULT GetBufferStatusForPinnedEvent(string in_pszEventName, out float out_fPercentBuffered, out int out_bCachePinnedMemoryFull)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetBufferStatusForPinnedEvent__SWIG_1(in_pszEventName, out out_fPercentBuffered, out out_bCachePinnedMemoryFull);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_0(in_eventID, in_gameObjectID, in_iPosition, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_1(in_eventID, in_gameObjectID, in_iPosition, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, int in_iPosition)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_2(in_eventID, in_gameObjectID, in_iPosition);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_3(in_pszEventName, in_gameObjectID, in_iPosition, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_4(in_pszEventName, in_gameObjectID, in_iPosition, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, int in_iPosition)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_5(in_pszEventName, in_gameObjectID, in_iPosition);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_6(in_eventID, in_gameObjectID, in_fPercent, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_7(in_eventID, in_gameObjectID, in_fPercent, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, float in_fPercent)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_8(in_eventID, in_gameObjectID, in_fPercent);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_9(in_pszEventName, in_gameObjectID, in_fPercent, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_10(in_pszEventName, in_gameObjectID, in_fPercent, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, float in_fPercent)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_11(in_pszEventName, in_gameObjectID, in_fPercent);
	}

	public static void CancelEventCallbackCookie(object in_pCookie)
	{
		AkCallbackManager.RemoveEventCallbackCookie(in_pCookie);
	}

	public static void CancelEventCallbackGameObject(ulong in_gameObjectID)
	{
		AkSoundEnginePINVOKE.CSharp_CancelEventCallbackGameObject(in_gameObjectID);
	}

	public static void CancelEventCallback(uint in_playingID)
	{
		AkCallbackManager.RemoveEventCallback(in_playingID);
	}

	public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, out int out_puPosition, bool in_bExtrapolate)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourcePlayPosition__SWIG_0(in_PlayingID, out out_puPosition, in_bExtrapolate);
	}

	public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, out int out_puPosition)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourcePlayPosition__SWIG_1(in_PlayingID, out out_puPosition);
	}

	public static AKRESULT GetSourceStreamBuffering(uint in_PlayingID, out int out_buffering, out int out_bIsBuffering)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourceStreamBuffering(in_PlayingID, out out_buffering, out out_bIsBuffering);
	}

	public static void StopAll(ulong in_gameObjectID)
	{
		AkSoundEnginePINVOKE.CSharp_StopAll__SWIG_0(in_gameObjectID);
	}

	public static void StopAll()
	{
		AkSoundEnginePINVOKE.CSharp_StopAll__SWIG_1();
	}

	public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_0(in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration)
	{
		AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_1(in_playingID, in_uTransitionDuration);
	}

	public static void StopPlayingID(uint in_playingID)
	{
		AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_2(in_playingID);
	}

	public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		AkSoundEnginePINVOKE.CSharp_ExecuteActionOnPlayingID__SWIG_0((int)in_ActionType, in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID, int in_uTransitionDuration)
	{
		AkSoundEnginePINVOKE.CSharp_ExecuteActionOnPlayingID__SWIG_1((int)in_ActionType, in_playingID, in_uTransitionDuration);
	}

	public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID)
	{
		AkSoundEnginePINVOKE.CSharp_ExecuteActionOnPlayingID__SWIG_2((int)in_ActionType, in_playingID);
	}

	public static void SetRandomSeed(uint in_uSeed)
	{
		AkSoundEnginePINVOKE.CSharp_SetRandomSeed(in_uSeed);
	}

	public static void MuteBackgroundMusic(bool in_bMute)
	{
		AkSoundEnginePINVOKE.CSharp_MuteBackgroundMusic(in_bMute);
	}

	public static bool GetBackgroundMusicMute()
	{
		return AkSoundEnginePINVOKE.CSharp_GetBackgroundMusicMute();
	}

	public static AKRESULT SendPluginCustomGameData(uint in_busID, ulong in_busObjectID, AkPluginType in_eType, uint in_uCompanyID, uint in_uPluginID, IntPtr in_pData, uint in_uSizeInBytes)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SendPluginCustomGameData(in_busID, in_busObjectID, (int)in_eType, in_uCompanyID, in_uPluginID, in_pData, in_uSizeInBytes);
	}

	public static AKRESULT UnregisterAllGameObj()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterAllGameObj();
	}

	public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType, AkSetPositionFlags in_eFlags)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_0(in_GameObjectID, in_pPositions.m_Buffer, in_NumPositions, (int)in_eMultiPositionType, (int)in_eFlags);
	}

	public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_1(in_GameObjectID, in_pPositions.m_Buffer, in_NumPositions, (int)in_eMultiPositionType);
	}

	public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_2(in_GameObjectID, in_pPositions.m_Buffer, in_NumPositions);
	}

	public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType, AkSetPositionFlags in_eFlags)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_3(in_GameObjectID, in_pPositions.m_Buffer, in_NumPositions, (int)in_eMultiPositionType, (int)in_eFlags);
	}

	public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_4(in_GameObjectID, in_pPositions.m_Buffer, in_NumPositions, (int)in_eMultiPositionType);
	}

	public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_5(in_GameObjectID, in_pPositions.m_Buffer, in_NumPositions);
	}

	public static AKRESULT SetScalingFactor(ulong in_GameObjectID, float in_fAttenuationScalingFactor)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetScalingFactor(in_GameObjectID, in_fAttenuationScalingFactor);
	}

	public static AKRESULT SetDistanceProbe(ulong in_listenerGameObjectID, ulong in_distanceProbeGameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetDistanceProbe(in_listenerGameObjectID, in_distanceProbeGameObjectID);
	}

	public static AKRESULT ClearBanks()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearBanks();
	}

	public static AKRESULT SetBankLoadIOSettings(float in_fThroughput, sbyte in_priority)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBankLoadIOSettings(in_fThroughput, in_priority);
	}

	public static AKRESULT LoadBank(string in_pszString, out uint out_bankID, uint in_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_0(in_pszString, out out_bankID, in_bankType);
	}

	public static AKRESULT LoadBank(string in_pszString, out uint out_bankID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_1(in_pszString, out out_bankID);
	}

	public static AKRESULT LoadBank(uint in_bankID, uint in_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_2(in_bankID, in_bankType);
	}

	public static AKRESULT LoadBank(uint in_bankID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_3(in_bankID);
	}

	public static AKRESULT LoadBankMemoryView(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, out uint out_bankID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryView__SWIG_0(in_pInMemoryBankPtr, in_uInMemoryBankSize, out out_bankID);
	}

	public static AKRESULT LoadBankMemoryView(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, out uint out_bankID, out uint out_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryView__SWIG_1(in_pInMemoryBankPtr, in_uInMemoryBankSize, out out_bankID, out out_bankType);
	}

	public static AKRESULT LoadBankMemoryCopy(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, out uint out_bankID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryCopy__SWIG_0(in_pInMemoryBankPtr, in_uInMemoryBankSize, out out_bankID);
	}

	public static AKRESULT LoadBankMemoryCopy(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, out uint out_bankID, out uint out_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryCopy__SWIG_1(in_pInMemoryBankPtr, in_uInMemoryBankSize, out out_bankID, out out_bankType);
	}

	public static AKRESULT LoadBank(string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID, uint in_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_4(in_pszString, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, out out_bankID, in_bankType);
	}

	public static AKRESULT LoadBank(string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_5(in_pszString, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, out out_bankID);
	}

	public static AKRESULT LoadBank(uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, uint in_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_6(in_bankID, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_bankType);
	}

	public static AKRESULT LoadBank(uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_7(in_bankID, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
	}

	public static AKRESULT LoadBankMemoryView(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryView__SWIG_2(in_pInMemoryBankPtr, in_uInMemoryBankSize, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, out out_bankID);
	}

	public static AKRESULT LoadBankMemoryView(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID, out uint out_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryView__SWIG_3(in_pInMemoryBankPtr, in_uInMemoryBankSize, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, out out_bankID, out out_bankType);
	}

	public static AKRESULT LoadBankMemoryCopy(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryCopy__SWIG_2(in_pInMemoryBankPtr, in_uInMemoryBankSize, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, out out_bankID);
	}

	public static AKRESULT LoadBankMemoryCopy(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID, out uint out_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryCopy__SWIG_3(in_pInMemoryBankPtr, in_uInMemoryBankSize, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, out out_bankID, out out_bankType);
	}

	public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr, uint in_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_0(in_pszString, in_pInMemoryBankPtr, in_bankType);
	}

	public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_1(in_pszString, in_pInMemoryBankPtr);
	}

	public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr, uint in_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_2(in_bankID, in_pInMemoryBankPtr, in_bankType);
	}

	public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_3(in_bankID, in_pInMemoryBankPtr);
	}

	public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, uint in_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_4(in_pszString, in_pInMemoryBankPtr, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_bankType);
	}

	public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_5(in_pszString, in_pInMemoryBankPtr, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
	}

	public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, uint in_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_6(in_bankID, in_pInMemoryBankPtr, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_bankType);
	}

	public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_7(in_bankID, in_pInMemoryBankPtr, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
	}

	public static void CancelBankCallbackCookie(object in_pCookie)
	{
		AkCallbackManager.RemoveBankCallback(in_pCookie);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkBankContent in_uFlags, uint in_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_0((int)in_PreparationType, in_pszString, (int)in_uFlags, in_bankType);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkBankContent in_uFlags)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_1((int)in_PreparationType, in_pszString, (int)in_uFlags);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_2((int)in_PreparationType, in_pszString);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkBankContent in_uFlags, uint in_bankType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_3((int)in_PreparationType, in_bankID, (int)in_uFlags, in_bankType);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkBankContent in_uFlags)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_4((int)in_PreparationType, in_bankID, (int)in_uFlags);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_5((int)in_PreparationType, in_bankID);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags, uint in_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_6((int)in_PreparationType, in_pszString, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, (int)in_uFlags, in_bankType);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_7((int)in_PreparationType, in_pszString, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, (int)in_uFlags);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_8((int)in_PreparationType, in_pszString, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags, uint in_bankType)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_9((int)in_PreparationType, in_bankID, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, (int)in_uFlags, in_bankType);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_10((int)in_PreparationType, in_bankID, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, (int)in_uFlags);
	}

	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_11((int)in_PreparationType, in_bankID, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
	}

	public static AKRESULT ClearPreparedEvents()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearPreparedEvents();
	}

	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent)
	{
		int num = 0;
		string[] array = in_ppszString;
		foreach (string text in array)
		{
			num += text.Length + 1;
		}
		int num2 = 2;
		IntPtr intPtr = Marshal.AllocHGlobal(num * num2 + 2);
		Marshal.WriteInt16(intPtr, (short)in_ppszString.Length);
		IntPtr destination = (IntPtr)(intPtr.ToInt64() + num2);
		array = in_ppszString;
		foreach (string text2 in array)
		{
			Marshal.Copy(text2.ToCharArray(), 0, destination, text2.Length);
			destination = (IntPtr)(destination.ToInt64() + num2 * text2.Length);
			Marshal.WriteInt16(destination, 0);
			destination = (IntPtr)(destination.ToInt64() + num2);
		}
		try
		{
			return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_0((int)in_PreparationType, intPtr, in_uNumEvent);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_1((int)in_PreparationType, in_pEventID, in_uNumEvent);
	}

	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		int num = 0;
		string[] array = in_ppszString;
		foreach (string text in array)
		{
			num += text.Length + 1;
		}
		int num2 = 2;
		IntPtr intPtr = Marshal.AllocHGlobal(num * num2 + 2);
		Marshal.WriteInt16(intPtr, (short)in_ppszString.Length);
		IntPtr destination = (IntPtr)(intPtr.ToInt64() + num2);
		array = in_ppszString;
		foreach (string text2 in array)
		{
			Marshal.Copy(text2.ToCharArray(), 0, destination, text2.Length);
			destination = (IntPtr)(destination.ToInt64() + num2 * text2.Length);
			Marshal.WriteInt16(destination, 0);
			destination = (IntPtr)(destination.ToInt64() + num2);
		}
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		try
		{
			return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_2((int)in_PreparationType, intPtr, in_uNumEvent, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_3((int)in_PreparationType, in_pEventID, in_uNumEvent, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
	}

	public static AKRESULT SetMedia(AkSourceSettingsArray in_pSourceSettings, uint in_uNumSourceSettings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMedia(in_pSourceSettings.GetBuffer(), in_uNumSourceSettings);
	}

	public static AKRESULT UnsetMedia(AkSourceSettingsArray in_pSourceSettings, uint in_uNumSourceSettings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnsetMedia(in_pSourceSettings.GetBuffer(), in_uNumSourceSettings);
	}

	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs)
	{
		int num = 0;
		string[] array = in_ppszGameSyncName;
		foreach (string text in array)
		{
			num += text.Length + 1;
		}
		int num2 = 2;
		IntPtr intPtr = Marshal.AllocHGlobal(num * num2 + 2);
		Marshal.WriteInt16(intPtr, (short)in_ppszGameSyncName.Length);
		IntPtr destination = (IntPtr)(intPtr.ToInt64() + num2);
		array = in_ppszGameSyncName;
		foreach (string text2 in array)
		{
			Marshal.Copy(text2.ToCharArray(), 0, destination, text2.Length);
			destination = (IntPtr)(destination.ToInt64() + num2 * text2.Length);
			Marshal.WriteInt16(destination, 0);
			destination = (IntPtr)(destination.ToInt64() + num2);
		}
		try
		{
			return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_0((int)in_PreparationType, (int)in_eGameSyncType, in_pszGroupName, intPtr, in_uNumGameSyncs);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_1((int)in_PreparationType, (int)in_eGameSyncType, in_GroupID, in_paGameSyncID, in_uNumGameSyncs);
	}

	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		int num = 0;
		string[] array = in_ppszGameSyncName;
		foreach (string text in array)
		{
			num += text.Length + 1;
		}
		int num2 = 2;
		IntPtr intPtr = Marshal.AllocHGlobal(num * num2 + 2);
		Marshal.WriteInt16(intPtr, (short)in_ppszGameSyncName.Length);
		IntPtr destination = (IntPtr)(intPtr.ToInt64() + num2);
		array = in_ppszGameSyncName;
		foreach (string text2 in array)
		{
			Marshal.Copy(text2.ToCharArray(), 0, destination, text2.Length);
			destination = (IntPtr)(destination.ToInt64() + num2 * text2.Length);
			Marshal.WriteInt16(destination, 0);
			destination = (IntPtr)(destination.ToInt64() + num2);
		}
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		try
		{
			return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_2((int)in_PreparationType, (int)in_eGameSyncType, in_pszGroupName, intPtr, in_uNumGameSyncs, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		in_pCookie = new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_3((int)in_PreparationType, (int)in_eGameSyncType, in_GroupID, in_paGameSyncID, in_uNumGameSyncs, IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
	}

	public static AKRESULT AddListener(ulong in_emitterGameObj, ulong in_listenerGameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddListener(in_emitterGameObj, in_listenerGameObj);
	}

	public static AKRESULT RemoveListener(ulong in_emitterGameObj, ulong in_listenerGameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveListener(in_emitterGameObj, in_listenerGameObj);
	}

	public static AKRESULT AddDefaultListener(ulong in_listenerGameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddDefaultListener(in_listenerGameObj);
	}

	public static AKRESULT RemoveDefaultListener(ulong in_listenerGameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveDefaultListener(in_listenerGameObj);
	}

	public static AKRESULT ResetListenersToDefault(ulong in_emitterGameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetListenersToDefault(in_emitterGameObj);
	}

	public static AKRESULT SetListenerSpatialization(ulong in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig, float[] in_pVolumeOffsets)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListenerSpatialization__SWIG_0(in_uListenerID, in_bSpatialized, AkChannelConfig.getCPtr(in_channelConfig), in_pVolumeOffsets);
	}

	public static AKRESULT SetListenerSpatialization(ulong in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListenerSpatialization__SWIG_1(in_uListenerID, in_bSpatialized, AkChannelConfig.getCPtr(in_channelConfig));
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_0(in_rtpcID, in_value, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_1(in_rtpcID, in_value, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_2(in_rtpcID, in_value, in_gameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_3(in_rtpcID, in_value, in_gameObjectID);
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_4(in_rtpcID, in_value);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_5(in_pszRtpcName, in_value, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_6(in_pszRtpcName, in_value, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_7(in_pszRtpcName, in_value, in_gameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_8(in_pszRtpcName, in_value, in_gameObjectID);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_9(in_pszRtpcName, in_value);
	}

	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_0(in_rtpcID, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_1(in_rtpcID, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_2(in_rtpcID, in_value, in_playingID, in_uValueChangeDuration);
	}

	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_3(in_rtpcID, in_value, in_playingID);
	}

	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_4(in_pszRtpcName, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_5(in_pszRtpcName, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_6(in_pszRtpcName, in_value, in_playingID, in_uValueChangeDuration);
	}

	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_7(in_pszRtpcName, in_value, in_playingID);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_0(in_rtpcID, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_1(in_rtpcID, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, int in_uValueChangeDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_2(in_rtpcID, in_gameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_3(in_rtpcID, in_gameObjectID);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_4(in_rtpcID);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_5(in_pszRtpcName, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_6(in_pszRtpcName, in_gameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, int in_uValueChangeDuration)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_7(in_pszRtpcName, in_gameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_8(in_pszRtpcName, in_gameObjectID);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_9(in_pszRtpcName);
	}

	public static AKRESULT SetSwitch(uint in_switchGroup, uint in_switchState, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_0(in_switchGroup, in_switchState, in_gameObjectID);
	}

	public static AKRESULT SetSwitch(string in_pszSwitchGroup, string in_pszSwitchState, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_1(in_pszSwitchGroup, in_pszSwitchState, in_gameObjectID);
	}

	public static AKRESULT PostTrigger(uint in_triggerID, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostTrigger__SWIG_0(in_triggerID, in_gameObjectID);
	}

	public static AKRESULT PostTrigger(string in_pszTrigger, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostTrigger__SWIG_1(in_pszTrigger, in_gameObjectID);
	}

	public static AKRESULT SetState(uint in_stateGroup, uint in_state)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetState__SWIG_0(in_stateGroup, in_state);
	}

	public static AKRESULT SetState(string in_pszStateGroup, string in_pszState)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetState__SWIG_1(in_pszStateGroup, in_pszState);
	}

	public static AKRESULT SetGameObjectAuxSendValues(ulong in_gameObjectID, AkAuxSendArray in_aAuxSendValues, uint in_uNumSendValues)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectAuxSendValues(in_gameObjectID, in_aAuxSendValues.GetBuffer(), in_uNumSendValues);
	}

	public static AKRESULT SetGameObjectOutputBusVolume(ulong in_emitterObjID, ulong in_listenerObjID, float in_fControlValue)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectOutputBusVolume(in_emitterObjID, in_listenerObjID, in_fControlValue);
	}

	public static AKRESULT SetActorMixerEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetActorMixerEffect(in_audioNodeID, in_uFXIndex, in_shareSetID);
	}

	public static AKRESULT SetBusEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusEffect__SWIG_0(in_audioNodeID, in_uFXIndex, in_shareSetID);
	}

	public static AKRESULT SetBusEffect(string in_pszBusName, uint in_uFXIndex, uint in_shareSetID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusEffect__SWIG_1(in_pszBusName, in_uFXIndex, in_shareSetID);
	}

	public static AKRESULT SetOutputDeviceEffect(ulong in_outputDeviceID, uint in_uFXIndex, uint in_FXShareSetID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetOutputDeviceEffect(in_outputDeviceID, in_uFXIndex, in_FXShareSetID);
	}

	public static AKRESULT SetMixer(uint in_audioNodeID, uint in_shareSetID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMixer__SWIG_0(in_audioNodeID, in_shareSetID);
	}

	public static AKRESULT SetMixer(string in_pszBusName, uint in_shareSetID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMixer__SWIG_1(in_pszBusName, in_shareSetID);
	}

	public static AKRESULT SetBusConfig(uint in_audioNodeID, AkChannelConfig in_channelConfig)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusConfig__SWIG_0(in_audioNodeID, AkChannelConfig.getCPtr(in_channelConfig));
	}

	public static AKRESULT SetBusConfig(string in_pszBusName, AkChannelConfig in_channelConfig)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusConfig__SWIG_1(in_pszBusName, AkChannelConfig.getCPtr(in_channelConfig));
	}

	public static AKRESULT SetObjectObstructionAndOcclusion(ulong in_EmitterID, ulong in_ListenerID, float in_fObstructionLevel, float in_fOcclusionLevel)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectObstructionAndOcclusion(in_EmitterID, in_ListenerID, in_fObstructionLevel, in_fOcclusionLevel);
	}

	public static AKRESULT SetMultipleObstructionAndOcclusion(ulong in_EmitterID, ulong in_uListenerID, AkObstructionOcclusionValuesArray in_fObstructionOcclusionValues, uint in_uNumOcclusionObstruction)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultipleObstructionAndOcclusion(in_EmitterID, in_uListenerID, in_fObstructionOcclusionValues.GetBuffer(), in_uNumOcclusionObstruction);
	}

	public static AKRESULT StartOutputCapture(string in_CaptureFileName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StartOutputCapture(in_CaptureFileName);
	}

	public static AKRESULT StopOutputCapture()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopOutputCapture();
	}

	public static AKRESULT AddOutputCaptureMarker(string in_MarkerText)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutputCaptureMarker(in_MarkerText);
	}

	public static AKRESULT AddOutputCaptureBinaryMarker(IntPtr in_pMarkerData, uint in_uMarkerDataSize)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutputCaptureBinaryMarker(in_pMarkerData, in_uMarkerDataSize);
	}

	public static uint GetSampleRate()
	{
		return AkSoundEnginePINVOKE.CSharp_GetSampleRate();
	}

	public static AKRESULT StartProfilerCapture(string in_CaptureFileName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StartProfilerCapture(in_CaptureFileName);
	}

	public static AKRESULT StopProfilerCapture()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopProfilerCapture();
	}

	public static AKRESULT SetOfflineRenderingFrameTime(float in_fFrameTimeInSeconds)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetOfflineRenderingFrameTime(in_fFrameTimeInSeconds);
	}

	public static AKRESULT SetOfflineRendering(bool in_bEnableOfflineRendering)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetOfflineRendering(in_bEnableOfflineRendering);
	}

	public static AKRESULT RemoveOutput(ulong in_idOutput)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveOutput(in_idOutput);
	}

	public static AKRESULT ReplaceOutput(AkOutputSettings in_Settings, ulong in_outputDeviceId, out ulong out_pOutputDeviceId)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ReplaceOutput__SWIG_0(AkOutputSettings.getCPtr(in_Settings), in_outputDeviceId, out out_pOutputDeviceId);
	}

	public static AKRESULT ReplaceOutput(AkOutputSettings in_Settings, ulong in_outputDeviceId)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ReplaceOutput__SWIG_1(AkOutputSettings.getCPtr(in_Settings), in_outputDeviceId);
	}

	public static ulong GetOutputID(uint in_idShareset, uint in_idDevice)
	{
		return AkSoundEnginePINVOKE.CSharp_GetOutputID__SWIG_0(in_idShareset, in_idDevice);
	}

	public static ulong GetOutputID(string in_szShareSet, uint in_idDevice)
	{
		return AkSoundEnginePINVOKE.CSharp_GetOutputID__SWIG_1(in_szShareSet, in_idDevice);
	}

	public static AKRESULT SetBusDevice(uint in_idBus, uint in_idNewDevice)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusDevice__SWIG_0(in_idBus, in_idNewDevice);
	}

	public static AKRESULT SetBusDevice(string in_BusName, string in_DeviceName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusDevice__SWIG_1(in_BusName, in_DeviceName);
	}

	public static AKRESULT GetDeviceList(uint in_ulCompanyID, uint in_ulPluginID, out uint io_maxNumDevices, AkDeviceDescriptionArray out_deviceDescriptions)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDeviceList__SWIG_0(in_ulCompanyID, in_ulPluginID, out io_maxNumDevices, out_deviceDescriptions.GetBuffer());
	}

	public static AKRESULT GetDeviceList(uint in_audioDeviceShareSetID, out uint io_maxNumDevices, AkDeviceDescriptionArray out_deviceDescriptions)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDeviceList__SWIG_1(in_audioDeviceShareSetID, out io_maxNumDevices, out_deviceDescriptions.GetBuffer());
	}

	public static AKRESULT SetOutputVolume(ulong in_idOutput, float in_fVolume)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetOutputVolume(in_idOutput, in_fVolume);
	}

	public static AKRESULT GetDeviceSpatialAudioSupport(uint in_idDevice)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDeviceSpatialAudioSupport(in_idDevice);
	}

	public static AKRESULT Suspend(bool in_bRenderAnyway, bool in_bFadeOut)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Suspend__SWIG_0(in_bRenderAnyway, in_bFadeOut);
	}

	public static AKRESULT Suspend(bool in_bRenderAnyway)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Suspend__SWIG_1(in_bRenderAnyway);
	}

	public static AKRESULT Suspend()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Suspend__SWIG_2();
	}

	public static AKRESULT WakeupFromSuspend(uint in_uDelayMs)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_WakeupFromSuspend__SWIG_0(in_uDelayMs);
	}

	public static AKRESULT WakeupFromSuspend()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_WakeupFromSuspend__SWIG_1();
	}

	public static uint GetBufferTick()
	{
		return AkSoundEnginePINVOKE.CSharp_GetBufferTick();
	}

	public static ulong GetSampleTick()
	{
		return AkSoundEnginePINVOKE.CSharp_GetSampleTick();
	}

	public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo, bool in_bExtrapolate)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPlayingSegmentInfo__SWIG_0(in_PlayingID, AkSegmentInfo.getCPtr(out_segmentInfo), in_bExtrapolate);
	}

	public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPlayingSegmentInfo__SWIG_1(in_PlayingID, AkSegmentInfo.getCPtr(out_segmentInfo));
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_0((int)in_eError, (int)in_eErrorLevel, in_playingID, in_gameObjID, in_audioNodeID, in_bIsBus);
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_1((int)in_eError, (int)in_eErrorLevel, in_playingID, in_gameObjID, in_audioNodeID);
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_2((int)in_eError, (int)in_eErrorLevel, in_playingID, in_gameObjID);
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_3((int)in_eError, (int)in_eErrorLevel, in_playingID);
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_4((int)in_eError, (int)in_eErrorLevel);
	}

	public static AKRESULT PostCodeVarArg(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, MsgContext msgContext)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCodeVarArg((int)in_eError, (int)in_eErrorLevel, MsgContext.getCPtr(msgContext));
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_0(in_pszError, (int)in_eErrorLevel, in_playingID, in_gameObjID, in_audioNodeID, in_bIsBus);
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_1(in_pszError, (int)in_eErrorLevel, in_playingID, in_gameObjID, in_audioNodeID);
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_2(in_pszError, (int)in_eErrorLevel, in_playingID, in_gameObjID);
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_3(in_pszError, (int)in_eErrorLevel, in_playingID);
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_4(in_pszError, (int)in_eErrorLevel);
	}

	public static AKRESULT ResetTranslator()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetTranslator();
	}

	public static int GetTimeStamp()
	{
		return AkSoundEnginePINVOKE.CSharp_GetTimeStamp();
	}

	public static void MonitorStreamMgrInit(AkStreamMgrSettings in_streamMgrSettings)
	{
		AkSoundEnginePINVOKE.CSharp_MonitorStreamMgrInit(AkStreamMgrSettings.getCPtr(in_streamMgrSettings));
	}

	public static void MonitorStreamingDeviceInit(uint in_deviceID, AkDeviceSettings in_deviceSettings)
	{
		AkSoundEnginePINVOKE.CSharp_MonitorStreamingDeviceInit(in_deviceID, AkDeviceSettings.getCPtr(in_deviceSettings));
	}

	public static void MonitorStreamingDeviceDestroyed(uint in_deviceID)
	{
		AkSoundEnginePINVOKE.CSharp_MonitorStreamingDeviceDestroyed(in_deviceID);
	}

	public static void MonitorStreamMgrTerm()
	{
		AkSoundEnginePINVOKE.CSharp_MonitorStreamMgrTerm();
	}

	public static void AkMemCpy(IntPtr pDest, IntPtr pSrc, uint uSize)
	{
		AkSoundEnginePINVOKE.CSharp_AkMemCpy(pDest, pSrc, uSize);
	}

	public static void AkMemMove(IntPtr pDest, IntPtr pSrc, uint uSize)
	{
		AkSoundEnginePINVOKE.CSharp_AkMemMove(pDest, pSrc, uSize);
	}

	public static void AkMemSet(IntPtr pDest, int iVal, uint uSize)
	{
		AkSoundEnginePINVOKE.CSharp_AkMemSet(pDest, iVal, uSize);
	}

	public static void AkGetDefaultHighPriorityThreadProperties(AkThreadProperties out_threadProperties)
	{
		AkSoundEnginePINVOKE.CSharp_AkGetDefaultHighPriorityThreadProperties(AkThreadProperties.getCPtr(out_threadProperties));
	}

	public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments, uint in_idSequence)
	{
		return AkSoundEnginePINVOKE.CSharp_ResolveDialogueEvent__SWIG_0(in_eventID, in_aArgumentValues, in_uNumArguments, in_idSequence);
	}

	public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments)
	{
		return AkSoundEnginePINVOKE.CSharp_ResolveDialogueEvent__SWIG_1(in_eventID, in_aArgumentValues, in_uNumArguments);
	}

	public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, out int out_iValue)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDialogueEventCustomPropertyValue__SWIG_0(in_eventID, in_uPropID, out out_iValue);
	}

	public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, out float out_fValue)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDialogueEventCustomPropertyValue__SWIG_1(in_eventID, in_uPropID, out out_fValue);
	}

	public static AKRESULT GetPosition(ulong in_GameObjectID, AkWorldTransform out_rPosition)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPosition(in_GameObjectID, AkWorldTransform.getCPtr(out_rPosition));
	}

	public static AKRESULT GetListenerPosition(ulong in_uListenerID, AkWorldTransform out_rPosition)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetListenerPosition(in_uListenerID, AkWorldTransform.getCPtr(out_rPosition));
	}

	public static AKRESULT GetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, uint in_playingID, out float out_rValue, ref int io_rValueType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetRTPCValue__SWIG_0(in_rtpcID, in_gameObjectID, in_playingID, out out_rValue, ref io_rValueType);
	}

	public static AKRESULT GetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, uint in_playingID, out float out_rValue, ref int io_rValueType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetRTPCValue__SWIG_1(in_pszRtpcName, in_gameObjectID, in_playingID, out out_rValue, ref io_rValueType);
	}

	public static AKRESULT GetSwitch(uint in_switchGroup, ulong in_gameObjectID, out uint out_rSwitchState)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSwitch__SWIG_0(in_switchGroup, in_gameObjectID, out out_rSwitchState);
	}

	public static AKRESULT GetSwitch(string in_pstrSwitchGroupName, ulong in_GameObj, out uint out_rSwitchState)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSwitch__SWIG_1(in_pstrSwitchGroupName, in_GameObj, out out_rSwitchState);
	}

	public static AKRESULT GetState(uint in_stateGroup, out uint out_rState)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetState__SWIG_0(in_stateGroup, out out_rState);
	}

	public static AKRESULT GetState(string in_pstrStateGroupName, out uint out_rState)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetState__SWIG_1(in_pstrStateGroupName, out out_rState);
	}

	public static AKRESULT GetGameObjectAuxSendValues(ulong in_gameObjectID, AkAuxSendArray out_paAuxSendValues, ref uint io_ruNumSendValues)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetGameObjectAuxSendValues(in_gameObjectID, out_paAuxSendValues.GetBuffer(), ref io_ruNumSendValues);
	}

	public static AKRESULT GetGameObjectDryLevelValue(ulong in_EmitterID, ulong in_ListenerID, out float out_rfControlValue)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetGameObjectDryLevelValue(in_EmitterID, in_ListenerID, out out_rfControlValue);
	}

	public static AKRESULT GetObjectObstructionAndOcclusion(ulong in_EmitterID, ulong in_ListenerID, out float out_rfObstructionLevel, out float out_rfOcclusionLevel)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetObjectObstructionAndOcclusion(in_EmitterID, in_ListenerID, out out_rfObstructionLevel, out out_rfOcclusionLevel);
	}

	public static AKRESULT QueryAudioObjectIDs(uint in_eventID, ref uint io_ruNumItems, AkObjectInfoArray out_aObjectInfos)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryAudioObjectIDs__SWIG_0(in_eventID, ref io_ruNumItems, out_aObjectInfos.GetBuffer());
	}

	public static AKRESULT QueryAudioObjectIDs(string in_pszEventName, ref uint io_ruNumItems, AkObjectInfoArray out_aObjectInfos)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryAudioObjectIDs__SWIG_1(in_pszEventName, ref io_ruNumItems, out_aObjectInfos.GetBuffer());
	}

	public static AKRESULT GetPositioningInfo(uint in_ObjectID, AkPositioningInfo out_rPositioningInfo)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPositioningInfo(in_ObjectID, AkPositioningInfo.getCPtr(out_rPositioningInfo));
	}

	public static bool GetIsGameObjectActive(ulong in_GameObjId)
	{
		return AkSoundEnginePINVOKE.CSharp_GetIsGameObjectActive(in_GameObjId);
	}

	public static float GetMaxRadius(ulong in_GameObjId)
	{
		return AkSoundEnginePINVOKE.CSharp_GetMaxRadius(in_GameObjId);
	}

	public static uint GetEventIDFromPlayingID(uint in_playingID)
	{
		return AkSoundEnginePINVOKE.CSharp_GetEventIDFromPlayingID(in_playingID);
	}

	public static ulong GetGameObjectFromPlayingID(uint in_playingID)
	{
		return AkSoundEnginePINVOKE.CSharp_GetGameObjectFromPlayingID(in_playingID);
	}

	public static AKRESULT GetPlayingIDsFromGameObject(ulong in_GameObjId, ref uint io_ruNumIDs, uint[] out_aPlayingIDs)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPlayingIDsFromGameObject(in_GameObjId, ref io_ruNumIDs, out_aPlayingIDs);
	}

	public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, out int out_iValue)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetCustomPropertyValue__SWIG_0(in_ObjectID, in_uPropID, out out_iValue);
	}

	public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, out float out_fValue)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetCustomPropertyValue__SWIG_1(in_ObjectID, in_uPropID, out out_fValue);
	}

	public static void AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(ref uint io_uChannelMask)
	{
		AkSoundEnginePINVOKE.CSharp_AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(ref io_uChannelMask);
	}

	public static void AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(ref uint io_uChannelMask)
	{
		AkSoundEnginePINVOKE.CSharp_AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(ref io_uChannelMask);
	}

	public static void AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(ref uint io_uChannelMask)
	{
		AkSoundEnginePINVOKE.CSharp_AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(ref io_uChannelMask);
	}

	public static byte ChannelMaskToNumChannels(uint in_uChannelMask)
	{
		return AkSoundEnginePINVOKE.CSharp_ChannelMaskToNumChannels(in_uChannelMask);
	}

	public static uint ChannelMaskFromNumChannels(uint in_uNumChannels)
	{
		return AkSoundEnginePINVOKE.CSharp_ChannelMaskFromNumChannels(in_uNumChannels);
	}

	public static byte ChannelBitToIndex(uint in_uChannelBit, uint in_uChannelMask)
	{
		return AkSoundEnginePINVOKE.CSharp_ChannelBitToIndex(in_uChannelBit, in_uChannelMask);
	}

	public static bool HasSurroundChannels(uint in_uChannelMask)
	{
		return AkSoundEnginePINVOKE.CSharp_HasSurroundChannels(in_uChannelMask);
	}

	public static bool HasStrictlyOnePairOfSurroundChannels(uint in_uChannelMask)
	{
		return AkSoundEnginePINVOKE.CSharp_HasStrictlyOnePairOfSurroundChannels(in_uChannelMask);
	}

	public static bool HasSideAndRearChannels(uint in_uChannelMask)
	{
		return AkSoundEnginePINVOKE.CSharp_HasSideAndRearChannels(in_uChannelMask);
	}

	public static bool HasHeightChannels(uint in_uChannelMask)
	{
		return AkSoundEnginePINVOKE.CSharp_HasHeightChannels(in_uChannelMask);
	}

	public static uint BackToSideChannels(uint in_uChannelMask)
	{
		return AkSoundEnginePINVOKE.CSharp_BackToSideChannels(in_uChannelMask);
	}

	public static uint StdChannelIndexToDisplayIndex(AkChannelOrdering in_eOrdering, uint in_uChannelMask, uint in_uChannelIdx)
	{
		return AkSoundEnginePINVOKE.CSharp_StdChannelIndexToDisplayIndex((int)in_eOrdering, in_uChannelMask, in_uChannelIdx);
	}

	public static AKRESULT SetGameObjectRadius(ulong in_gameObjectID, float in_outerRadius, float in_innerRadius)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectRadius(in_gameObjectID, in_outerRadius, in_innerRadius);
	}

	public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, string in_name, uint in_AuxBusID, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetImageSource__SWIG_0(in_srcID, AkImageSourceSettings.getCPtr(in_info), in_name, in_AuxBusID, in_gameObjectID);
	}

	public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, string in_name, uint in_AuxBusID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetImageSource__SWIG_1(in_srcID, AkImageSourceSettings.getCPtr(in_info), in_name, in_AuxBusID);
	}

	public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, string in_name)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetImageSource__SWIG_2(in_srcID, AkImageSourceSettings.getCPtr(in_info), in_name);
	}

	public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveImageSource__SWIG_0(in_srcID, in_AuxBusID, in_gameObjectID);
	}

	public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveImageSource__SWIG_1(in_srcID, in_AuxBusID);
	}

	public static AKRESULT RemoveImageSource(uint in_srcID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveImageSource__SWIG_2(in_srcID);
	}

	public static AKRESULT ClearImageSources(uint in_AuxBusID, ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearImageSources__SWIG_0(in_AuxBusID, in_gameObjectID);
	}

	public static AKRESULT ClearImageSources(uint in_AuxBusID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearImageSources__SWIG_1(in_AuxBusID);
	}

	public static AKRESULT ClearImageSources()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearImageSources__SWIG_2();
	}

	public static AKRESULT RemoveGeometry(ulong in_SetID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveGeometry(in_SetID);
	}

	public static AKRESULT RemoveGeometryInstance(ulong in_GeometryInstanceID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveGeometryInstance(in_GeometryInstanceID);
	}

	public static AKRESULT RemoveRoom(ulong in_RoomID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveRoom(in_RoomID);
	}

	public static AKRESULT RemovePortal(ulong in_PortalID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemovePortal(in_PortalID);
	}

	public static AKRESULT SetReverbZone(ulong in_ReverbZone, ulong in_ParentRoom, float in_transitionRegionWidth)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetReverbZone(in_ReverbZone, in_ParentRoom, in_transitionRegionWidth);
	}

	public static AKRESULT RemoveReverbZone(ulong in_ReverbZone)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveReverbZone(in_ReverbZone);
	}

	public static AKRESULT SetGameObjectInRoom(ulong in_gameObjectID, ulong in_CurrentRoomID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectInRoom(in_gameObjectID, in_CurrentRoomID);
	}

	public static AKRESULT UnsetGameObjectInRoom(ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnsetGameObjectInRoom(in_gameObjectID);
	}

	public static AKRESULT SetReflectionsOrder(uint in_uReflectionsOrder, bool in_bUpdatePaths)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetReflectionsOrder(in_uReflectionsOrder, in_bUpdatePaths);
	}

	public static AKRESULT SetDiffractionOrder(uint in_uDiffractionOrder, bool in_bUpdatePaths)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetDiffractionOrder(in_uDiffractionOrder, in_bUpdatePaths);
	}

	public static AKRESULT SetMaxEmitterRoomAuxSends(uint in_uMaxEmitterRoomAuxSends)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMaxEmitterRoomAuxSends(in_uMaxEmitterRoomAuxSends);
	}

	public static AKRESULT SetNumberOfPrimaryRays(uint in_uNbPrimaryRays)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetNumberOfPrimaryRays(in_uNbPrimaryRays);
	}

	public static AKRESULT SetLoadBalancingSpread(uint in_uNbFrames)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetLoadBalancingSpread(in_uNbFrames);
	}

	public static AKRESULT SetEarlyReflectionsAuxSend(ulong in_gameObjectID, uint in_auxBusID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetEarlyReflectionsAuxSend(in_gameObjectID, in_auxBusID);
	}

	public static AKRESULT SetEarlyReflectionsVolume(ulong in_gameObjectID, float in_fSendVolume)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetEarlyReflectionsVolume(in_gameObjectID, in_fSendVolume);
	}

	public static AKRESULT SetPortalObstructionAndOcclusion(ulong in_PortalID, float in_fObstruction, float in_fOcclusion)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetPortalObstructionAndOcclusion(in_PortalID, in_fObstruction, in_fOcclusion);
	}

	public static AKRESULT SetGameObjectToPortalObstruction(ulong in_gameObjectID, ulong in_PortalID, float in_fObstruction)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectToPortalObstruction(in_gameObjectID, in_PortalID, in_fObstruction);
	}

	public static AKRESULT SetPortalToPortalObstruction(ulong in_PortalID0, ulong in_PortalID1, float in_fObstruction)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetPortalToPortalObstruction(in_PortalID0, in_PortalID1, in_fObstruction);
	}

	public static AKRESULT QueryWetDiffraction(ulong in_portal, out float out_wetDiffraction)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryWetDiffraction(in_portal, out out_wetDiffraction);
	}

	public static AKRESULT ResetStochasticEngine()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetStochasticEngine();
	}

	public static AKRESULT GetFastPathSettings(AkInitSettings in_settings, AkPlatformInitSettings in_pfSettings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetFastPathSettings(AkInitSettings.getCPtr(in_settings), AkPlatformInitSettings.getCPtr(in_pfSettings));
	}

	public static void SetErrorLogger(AkLogger.ErrorLoggerInteropDelegate logger)
	{
		AkSoundEnginePINVOKE.CSharp_SetErrorLogger__SWIG_0(logger);
	}

	public static void SetErrorLogger()
	{
		AkSoundEnginePINVOKE.CSharp_SetErrorLogger__SWIG_1();
	}

	public static void SetAudioInputCallbacks(AkAudioInputManager.AudioSamplesInteropDelegate getAudioSamples, AkAudioInputManager.AudioFormatInteropDelegate getAudioFormat)
	{
		AkSoundEnginePINVOKE.CSharp_SetAudioInputCallbacks(getAudioSamples, getAudioFormat);
	}

	public static AKRESULT Init(AkInitializationSettings settings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Init(AkInitializationSettings.getCPtr(settings));
	}

	public static AKRESULT InitSpatialAudio(AkSpatialAudioInitSettings settings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_InitSpatialAudio(AkSpatialAudioInitSettings.getCPtr(settings));
	}

	public static AKRESULT InitCommunication(AkCommunicationSettings settings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_InitCommunication(AkCommunicationSettings.getCPtr(settings));
	}

	public static void Term()
	{
		AkSoundEnginePINVOKE.CSharp_Term();
	}

	public static AKRESULT RegisterGameObjInternal(ulong in_GameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal(in_GameObj);
	}

	public static AKRESULT UnregisterGameObjInternal(ulong in_GameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterGameObjInternal(in_GameObj);
	}

	public static AKRESULT RegisterGameObjInternal_WithName(ulong in_GameObj, string in_pszObjName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal_WithName(in_GameObj, in_pszObjName);
	}

	public static AKRESULT SetBasePath(string in_pszBasePath)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBasePath(in_pszBasePath);
	}

	public static AKRESULT SetCurrentLanguage(string in_pszAudioSrcPath)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetCurrentLanguage(in_pszAudioSrcPath);
	}

	public static AKRESULT LoadFilePackage(string in_pszFilePackageName, out uint out_uPackageID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadFilePackage(in_pszFilePackageName, out out_uPackageID);
	}

	public static AKRESULT AddBasePath(string in_pszBasePath)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddBasePath(in_pszBasePath);
	}

	public static AKRESULT SetGameName(string in_GameName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameName(in_GameName);
	}

	public static AKRESULT SetDecodedBankPath(string in_DecodedPath)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetDecodedBankPath(in_DecodedPath);
	}

	public static AKRESULT LoadAndDecodeBank(string in_pszString, bool in_bSaveDecodedBank, out uint out_bankID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadAndDecodeBank(in_pszString, in_bSaveDecodedBank, out out_bankID);
	}

	public static AKRESULT LoadAndDecodeBankFromMemory(IntPtr in_BankData, uint in_BankDataSize, bool in_bSaveDecodedBank, string in_DecodedBankName, bool in_bIsLanguageSpecific, out uint out_bankID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadAndDecodeBankFromMemory(in_BankData, in_BankDataSize, in_bSaveDecodedBank, in_DecodedBankName, in_bIsLanguageSpecific, out out_bankID);
	}

	public static string GetCurrentLanguage()
	{
		return StringFromIntPtrOSString(AkSoundEnginePINVOKE.CSharp_GetCurrentLanguage());
	}

	public static AKRESULT UnloadFilePackage(uint in_uPackageID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadFilePackage(in_uPackageID);
	}

	public static AKRESULT UnloadAllFilePackages()
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadAllFilePackages();
	}

	public static AKRESULT SetObjectPosition(ulong in_GameObjectID, Vector3 Pos, Vector3 Front, Vector3 Top)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition(in_GameObjectID, Pos, Front, Top);
	}

	public static AKRESULT GetSourceMultiplePlayPositions(uint in_PlayingID, uint[] out_audioNodeID, uint[] out_mediaID, int[] out_msTime, ref uint io_pcPositions, bool in_bExtrapolate)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourceMultiplePlayPositions__SWIG_0(in_PlayingID, out_audioNodeID, out_mediaID, out_msTime, ref io_pcPositions, in_bExtrapolate);
	}

	public static AKRESULT GetSourceMultiplePlayPositions(uint in_PlayingID, uint[] out_audioNodeID, uint[] out_mediaID, int[] out_msTime, ref uint io_pcPositions)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourceMultiplePlayPositions__SWIG_1(in_PlayingID, out_audioNodeID, out_mediaID, out_msTime, ref io_pcPositions);
	}

	public static AKRESULT SetListeners(ulong in_emitterGameObj, ulong[] in_pListenerGameObjs, uint in_uNumListeners)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListeners(in_emitterGameObj, in_pListenerGameObjs, in_uNumListeners);
	}

	public static AKRESULT SetDefaultListeners(ulong[] in_pListenerObjs, uint in_uNumListeners)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetDefaultListeners(in_pListenerObjs, in_uNumListeners);
	}

	public static uint GetNumOutputDevices(uint in_AudioDeviceShareSetID)
	{
		return AkSoundEnginePINVOKE.CSharp_GetNumOutputDevices(in_AudioDeviceShareSetID);
	}

	public static AKRESULT AddOutput(AkOutputSettings in_Settings, out ulong out_pDeviceID, ulong[] in_pListenerIDs, uint in_uNumListeners)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_0(AkOutputSettings.getCPtr(in_Settings), out out_pDeviceID, in_pListenerIDs, in_uNumListeners);
	}

	public static AKRESULT AddOutput(AkOutputSettings in_Settings, out ulong out_pDeviceID, ulong[] in_pListenerIDs)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_1(AkOutputSettings.getCPtr(in_Settings), out out_pDeviceID, in_pListenerIDs);
	}

	public static AKRESULT AddOutput(AkOutputSettings in_Settings, out ulong out_pDeviceID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_2(AkOutputSettings.getCPtr(in_Settings), out out_pDeviceID);
	}

	public static AKRESULT AddOutput(AkOutputSettings in_Settings)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_3(AkOutputSettings.getCPtr(in_Settings));
	}

	public static void GetDefaultStreamSettings(AkStreamMgrSettings out_settings)
	{
		AkSoundEnginePINVOKE.CSharp_GetDefaultStreamSettings(AkStreamMgrSettings.getCPtr(out_settings));
	}

	public static void GetDefaultDeviceSettings(AkDeviceSettings out_settings)
	{
		AkSoundEnginePINVOKE.CSharp_GetDefaultDeviceSettings(AkDeviceSettings.getCPtr(out_settings));
	}

	public static void GetDefaultMusicSettings(AkMusicSettings out_settings)
	{
		AkSoundEnginePINVOKE.CSharp_GetDefaultMusicSettings(AkMusicSettings.getCPtr(out_settings));
	}

	public static void GetDefaultInitSettings(AkInitSettings out_settings)
	{
		AkSoundEnginePINVOKE.CSharp_GetDefaultInitSettings(AkInitSettings.getCPtr(out_settings));
	}

	public static void GetDefaultPlatformInitSettings(AkPlatformInitSettings out_settings)
	{
		AkSoundEnginePINVOKE.CSharp_GetDefaultPlatformInitSettings(AkPlatformInitSettings.getCPtr(out_settings));
	}

	public static uint GetMajorMinorVersion()
	{
		return AkSoundEnginePINVOKE.CSharp_GetMajorMinorVersion();
	}

	public static uint GetSubminorBuildVersion()
	{
		return AkSoundEnginePINVOKE.CSharp_GetSubminorBuildVersion();
	}

	public static void StartResourceMonitoring()
	{
		AkSoundEnginePINVOKE.CSharp_StartResourceMonitoring();
	}

	public static void StopResourceMonitoring()
	{
		AkSoundEnginePINVOKE.CSharp_StopResourceMonitoring();
	}

	public static void GetResourceMonitorDataSummary(AkResourceMonitorDataSummary resourceMonitorDataSummary)
	{
		AkSoundEnginePINVOKE.CSharp_GetResourceMonitorDataSummary(AkResourceMonitorDataSummary.getCPtr(resourceMonitorDataSummary));
	}

	public static void StartDeviceCapture(ulong in_idOutputDeviceID)
	{
		AkSoundEnginePINVOKE.CSharp_StartDeviceCapture(in_idOutputDeviceID);
	}

	public static void StopDeviceCapture(ulong in_idOutputDeviceID)
	{
		AkSoundEnginePINVOKE.CSharp_StopDeviceCapture(in_idOutputDeviceID);
	}

	public static void ClearCaptureData()
	{
		AkSoundEnginePINVOKE.CSharp_ClearCaptureData();
	}

	public static uint UpdateCaptureSampleCount(ulong in_idOutputDeviceID)
	{
		return AkSoundEnginePINVOKE.CSharp_UpdateCaptureSampleCount(in_idOutputDeviceID);
	}

	public static uint GetCaptureSamples(ulong in_idOutputDeviceID, float[] out_pSamples, uint in_uBufferSize)
	{
		return AkSoundEnginePINVOKE.CSharp_GetCaptureSamples(in_idOutputDeviceID, out_pSamples, in_uBufferSize);
	}

	public static AKRESULT SetRoomPortal(ulong in_PortalID, ulong FrontRoom, ulong BackRoom, AkTransform Transform, AkExtent Extent, bool bEnabled, string in_pName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRoomPortal(in_PortalID, FrontRoom, BackRoom, AkTransform.getCPtr(Transform), AkExtent.getCPtr(Extent), bEnabled, in_pName);
	}

	public static AKRESULT SetRoom(ulong in_RoomID, AkRoomParams in_roomParams, ulong GeometryInstanceID, string in_pName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRoom(in_RoomID, AkRoomParams.getCPtr(in_roomParams), GeometryInstanceID, in_pName);
	}

	public static AKRESULT RegisterSpatialAudioListener(ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterSpatialAudioListener(in_gameObjectID);
	}

	public static AKRESULT UnregisterSpatialAudioListener(ulong in_gameObjectID)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterSpatialAudioListener(in_gameObjectID);
	}

	public static AKRESULT SetGeometry(ulong in_GeomSetID, AkTriangleArray Triangles, uint NumTriangles, Vector3[] Vertices, uint NumVertices, AkAcousticSurfaceArray Surfaces, uint NumSurfaces, bool EnableDiffraction, bool EnableDiffractionOnBoundaryEdges)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGeometry(in_GeomSetID, Triangles.GetBuffer(), NumTriangles, Vertices, NumVertices, Surfaces.GetBuffer(), NumSurfaces, EnableDiffraction, EnableDiffractionOnBoundaryEdges);
	}

	public static AKRESULT SetGeometryInstance(ulong in_GeomInstanceID, AkTransform Transform, Vector3 Scale, ulong GeometrySetID, ulong RoomID, bool UseForReflectionAndDiffraction)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGeometryInstance(in_GeomInstanceID, AkTransform.getCPtr(Transform), Scale, GeometrySetID, RoomID, UseForReflectionAndDiffraction);
	}

	public static AKRESULT QueryReflectionPaths(ulong in_gameObjectID, uint in_positionIndex, ref Vector3 out_listenerPos, ref Vector3 out_emitterPos, AkReflectionPathInfoArray out_aPaths, out uint io_uArraySize)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryReflectionPaths(in_gameObjectID, in_positionIndex, ref out_listenerPos, ref out_emitterPos, out_aPaths.GetBuffer(), out io_uArraySize);
	}

	public static AKRESULT QueryDiffractionPaths(ulong in_gameObjectID, uint in_positionIndex, ref Vector3 out_listenerPos, ref Vector3 out_emitterPos, AkDiffractionPathInfoArray out_aPaths, out uint io_uArraySize)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryDiffractionPaths(in_gameObjectID, in_positionIndex, ref out_listenerPos, ref out_emitterPos, out_aPaths.GetBuffer(), out io_uArraySize);
	}

	public static void PerformStreamMgrIO()
	{
		AkSoundEnginePINVOKE.CSharp_PerformStreamMgrIO();
	}

	public static string StringFromIntPtrOSString(IntPtr ptr)
	{
		return StringFromIntPtrString(ptr);
	}

	public static string StringFromIntPtrString(IntPtr ptr)
	{
		return Marshal.PtrToStringAnsi(ptr);
	}

	public static string StringFromIntPtrWString(IntPtr ptr)
	{
		return Marshal.PtrToStringUni(ptr);
	}

	private static ulong InternalGameObjectHash(GameObject gameObject)
	{
		if (!(gameObject == null))
		{
			return (ulong)gameObject.GetInstanceID();
		}
		return ulong.MaxValue;
	}

	public static ulong GetAkGameObjectID(GameObject gameObject)
	{
		return gameObjectHash(gameObject);
	}

	public static AKRESULT RegisterGameObj(GameObject gameObject)
	{
		ulong akGameObjectID = GetAkGameObjectID(gameObject);
		int result = AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal(akGameObjectID);
		PostRegisterGameObjUserHook((AKRESULT)result, gameObject, akGameObjectID);
		return (AKRESULT)result;
	}

	public static AKRESULT RegisterGameObj(GameObject gameObject, string name)
	{
		ulong akGameObjectID = GetAkGameObjectID(gameObject);
		int result = AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal_WithName(akGameObjectID, name);
		PostRegisterGameObjUserHook((AKRESULT)result, gameObject, akGameObjectID);
		return (AKRESULT)result;
	}

	public static AKRESULT UnregisterGameObj(GameObject gameObject)
	{
		if (gameObject == null)
		{
			return AKRESULT.AK_Success;
		}
		ulong akGameObjectID = GetAkGameObjectID(gameObject);
		int result = AkSoundEnginePINVOKE.CSharp_UnregisterGameObjInternal(akGameObjectID);
		PostUnregisterGameObjUserHook((AKRESULT)result, gameObject, akGameObjectID);
		return (AKRESULT)result;
	}

	public static void UnregisterAllGameObjects()
	{
		UnregisterAllGameObj();
		ClearRegisteredGameObjects();
	}

	public static AKRESULT SetObjectPosition(GameObject gameObject, Transform transform)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition(GetAkGameObjectID(gameObject), transform.position, transform.forward, transform.up);
	}

	public static AKRESULT SetObjectPosition(GameObject gameObject, float posX, float posY, float posZ, float frontX, float frontY, float frontZ, float topX, float topY, float topZ)
	{
		ulong akGameObjectID = GetAkGameObjectID(gameObject);
		Vector3 jarg = new Vector3(posX, posY, posZ);
		Vector3 jarg2 = new Vector3(frontX, frontY, frontZ);
		Vector3 jarg3 = new Vector3(topX, topY, topZ);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition(akGameObjectID, jarg, jarg2, jarg3);
	}

	public static void PreGameObjectAPICall(GameObject gameObject, ulong id)
	{
		PreGameObjectAPICallUserHook(gameObject, id);
	}

	private static void PreGameObjectAPICallUserHook(GameObject gameObject, ulong id)
	{
		if (!IsInRegisteredList(id) && IsInitialized())
		{
			AutoRegister(gameObject, id);
		}
	}

	private static void PostRegisterGameObjUserHook(AKRESULT result, GameObject gameObject, ulong id)
	{
		if (result == AKRESULT.AK_Success)
		{
			RegisteredGameObjects.Add(id);
		}
	}

	private static void PostUnregisterGameObjUserHook(AKRESULT result, GameObject gameObject, ulong id)
	{
		if (result == AKRESULT.AK_Success)
		{
			RegisteredGameObjects.Remove(id);
		}
	}

	private static void ClearRegisteredGameObjects()
	{
		RegisteredGameObjects.Clear();
	}

	public static uint DynamicSequenceOpen(GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, AkDynamicSequenceType in_eDynamicSequenceType)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_0(akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, (int)in_eDynamicSequenceType);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint DynamicSequenceOpen(GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_1(akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint DynamicSequenceOpen(GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		uint num = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_2(akGameObjectID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_0(in_eventID, akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer(), in_PlayingID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_1(in_eventID, akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer());
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_2(in_eventID, akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_3(in_eventID, akGameObjectID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_4(in_pszEventName, akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer(), in_PlayingID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_5(in_pszEventName, akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero, in_cExternals, in_pExternalSources.GetBuffer());
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		in_pCookie = AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_6(in_pszEventName, akGameObjectID, in_uFlags, (in_uFlags != 0) ? ((IntPtr)1) : IntPtr.Zero, (in_pCookie != null) ? ((IntPtr)in_pCookie.GetHashCode()) : IntPtr.Zero);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		uint num = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_7(in_pszEventName, akGameObjectID);
		AkCallbackManager.SetLastAddedPlayingID(num);
		return num;
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_0(in_eventID, (int)in_ActionType, akGameObjectID, in_uTransitionDuration, (int)in_eFadeCurve, in_PlayingID);
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_1(in_eventID, (int)in_ActionType, akGameObjectID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_2(in_eventID, (int)in_ActionType, akGameObjectID, in_uTransitionDuration);
	}

	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_3(in_eventID, (int)in_ActionType, akGameObjectID);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_5(in_pszEventName, (int)in_ActionType, akGameObjectID, in_uTransitionDuration, (int)in_eFadeCurve, in_PlayingID);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_6(in_pszEventName, (int)in_ActionType, akGameObjectID, in_uTransitionDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_7(in_pszEventName, (int)in_ActionType, akGameObjectID, in_uTransitionDuration);
	}

	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_8(in_pszEventName, (int)in_ActionType, akGameObjectID);
	}

	public static AKRESULT PostMIDIOnEvent(uint in_eventID, GameObject in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostMIDIOnEvent__SWIG_3(in_eventID, akGameObjectID, in_pPosts.GetBuffer(), in_uNumPosts);
	}

	public static AKRESULT StopMIDIOnEvent(uint in_eventID, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_1(in_eventID, akGameObjectID);
	}

	public static AKRESULT StopMIDIOnEvent(uint in_eventID, GameObject in_gameObjectID, uint in_playingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_0(in_eventID, akGameObjectID, in_playingID);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_0(in_eventID, akGameObjectID, in_iPosition, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_1(in_eventID, akGameObjectID, in_iPosition, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_2(in_eventID, akGameObjectID, in_iPosition);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_3(in_pszEventName, akGameObjectID, in_iPosition, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_4(in_pszEventName, akGameObjectID, in_iPosition, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_5(in_pszEventName, akGameObjectID, in_iPosition);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_6(in_eventID, akGameObjectID, in_fPercent, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_7(in_eventID, akGameObjectID, in_fPercent, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_8(in_eventID, akGameObjectID, in_fPercent);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_9(in_pszEventName, akGameObjectID, in_fPercent, in_bSeekToNearestMarker, in_PlayingID);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_10(in_pszEventName, akGameObjectID, in_fPercent, in_bSeekToNearestMarker);
	}

	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_11(in_pszEventName, akGameObjectID, in_fPercent);
	}

	public static void CancelEventCallbackGameObject(GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		AkSoundEnginePINVOKE.CSharp_CancelEventCallbackGameObject(akGameObjectID);
	}

	public static void StopAll(GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		AkSoundEnginePINVOKE.CSharp_StopAll__SWIG_0(akGameObjectID);
	}

	public static AKRESULT SendPluginCustomGameData(uint in_busID, GameObject in_busObjectID, AkPluginType in_eType, uint in_uCompanyID, uint in_uPluginID, IntPtr in_pData, uint in_uSizeInBytes)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_busObjectID);
		PreGameObjectAPICall(in_busObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SendPluginCustomGameData(in_busID, akGameObjectID, (int)in_eType, in_uCompanyID, in_uPluginID, in_pData, in_uSizeInBytes);
	}

	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_1(GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer, in_NumPositions, (int)in_eMultiPositionType);
	}

	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_2(GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer, in_NumPositions);
	}

	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_4(GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer, in_NumPositions, (int)in_eMultiPositionType);
	}

	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_5(GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer, in_NumPositions);
	}

	public static AKRESULT SetScalingFactor(GameObject in_GameObjectID, float in_fAttenuationScalingFactor)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetScalingFactor(GetAkGameObjectID(in_GameObjectID), in_fAttenuationScalingFactor);
	}

	public static AKRESULT AddListener(GameObject in_emitterGameObj, GameObject in_listenerGameObj)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_emitterGameObj);
		PreGameObjectAPICall(in_emitterGameObj, akGameObjectID);
		ulong akGameObjectID2 = GetAkGameObjectID(in_listenerGameObj);
		PreGameObjectAPICall(in_listenerGameObj, akGameObjectID2);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddListener(akGameObjectID, akGameObjectID2);
	}

	public static AKRESULT RemoveListener(GameObject in_emitterGameObj, GameObject in_listenerGameObj)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_emitterGameObj);
		PreGameObjectAPICall(in_emitterGameObj, akGameObjectID);
		ulong akGameObjectID2 = GetAkGameObjectID(in_listenerGameObj);
		PreGameObjectAPICall(in_listenerGameObj, akGameObjectID2);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveListener(akGameObjectID, akGameObjectID2);
	}

	public static AKRESULT AddDefaultListener(GameObject in_listenerGameObj)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_listenerGameObj);
		PreGameObjectAPICall(in_listenerGameObj, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddDefaultListener(akGameObjectID);
	}

	public static AKRESULT RemoveDefaultListener(GameObject in_listenerGameObj)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_listenerGameObj);
		PreGameObjectAPICall(in_listenerGameObj, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveDefaultListener(akGameObjectID);
	}

	public static AKRESULT ResetListenersToDefault(GameObject in_emitterGameObj)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_emitterGameObj);
		PreGameObjectAPICall(in_emitterGameObj, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetListenersToDefault(akGameObjectID);
	}

	public static AKRESULT SetListenerSpatialization(GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig, float[] in_pVolumeOffsets)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_uListenerID);
		PreGameObjectAPICall(in_uListenerID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListenerSpatialization__SWIG_0(akGameObjectID, in_bSpatialized, AkChannelConfig.getCPtr(in_channelConfig), in_pVolumeOffsets);
	}

	public static AKRESULT SetListenerSpatialization(GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_uListenerID);
		PreGameObjectAPICall(in_uListenerID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListenerSpatialization__SWIG_1(akGameObjectID, in_bSpatialized, AkChannelConfig.getCPtr(in_channelConfig));
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_0(in_rtpcID, in_value, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_1(in_rtpcID, in_value, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_2(in_rtpcID, in_value, akGameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_3(in_rtpcID, in_value, akGameObjectID);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_5(in_pszRtpcName, in_value, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_6(in_pszRtpcName, in_value, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_7(in_pszRtpcName, in_value, akGameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_8(in_pszRtpcName, in_value, akGameObjectID);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_0(in_rtpcID, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_1(in_rtpcID, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_2(in_rtpcID, akGameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_3(in_rtpcID, akGameObjectID);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_5(in_pszRtpcName, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_6(in_pszRtpcName, akGameObjectID, in_uValueChangeDuration, (int)in_eFadeCurve);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_7(in_pszRtpcName, akGameObjectID, in_uValueChangeDuration);
	}

	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_8(in_pszRtpcName, akGameObjectID);
	}

	public static AKRESULT SetSwitch(uint in_switchGroup, uint in_switchState, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_0(in_switchGroup, in_switchState, akGameObjectID);
	}

	public static AKRESULT SetSwitch(string in_pszSwitchGroup, string in_pszSwitchState, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_1(in_pszSwitchGroup, in_pszSwitchState, akGameObjectID);
	}

	public static AKRESULT PostTrigger(uint in_triggerID, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostTrigger__SWIG_0(in_triggerID, akGameObjectID);
	}

	public static AKRESULT PostTrigger(string in_pszTrigger, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostTrigger__SWIG_1(in_pszTrigger, akGameObjectID);
	}

	public static AKRESULT SetGameObjectAuxSendValues(GameObject in_gameObjectID, AkAuxSendArray in_aAuxSendValues, uint in_uNumSendValues)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectAuxSendValues(akGameObjectID, in_aAuxSendValues.GetBuffer(), in_uNumSendValues);
	}

	public static AKRESULT SetGameObjectOutputBusVolume(GameObject in_emitterObjID, GameObject in_listenerObjID, float in_fControlValue)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_emitterObjID);
		PreGameObjectAPICall(in_emitterObjID, akGameObjectID);
		ulong akGameObjectID2 = GetAkGameObjectID(in_listenerObjID);
		PreGameObjectAPICall(in_listenerObjID, akGameObjectID2);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectOutputBusVolume(akGameObjectID, akGameObjectID2, in_fControlValue);
	}

	public static AKRESULT SetObjectObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_ListenerID, float in_fObstructionLevel, float in_fOcclusionLevel)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_EmitterID);
		PreGameObjectAPICall(in_EmitterID, akGameObjectID);
		ulong akGameObjectID2 = GetAkGameObjectID(in_ListenerID);
		PreGameObjectAPICall(in_ListenerID, akGameObjectID2);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectObstructionAndOcclusion(akGameObjectID, akGameObjectID2, in_fObstructionLevel, in_fOcclusionLevel);
	}

	public static AKRESULT SetMultipleObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_uListenerID, AkObstructionOcclusionValuesArray in_fObstructionOcclusionValues, uint in_uNumOcclusionObstruction)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_EmitterID);
		PreGameObjectAPICall(in_EmitterID, akGameObjectID);
		ulong akGameObjectID2 = GetAkGameObjectID(in_uListenerID);
		PreGameObjectAPICall(in_uListenerID, akGameObjectID2);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultipleObstructionAndOcclusion(akGameObjectID, akGameObjectID2, in_fObstructionOcclusionValues.GetBuffer(), in_uNumOcclusionObstruction);
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjID);
		PreGameObjectAPICall(in_gameObjID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_0((int)in_eError, (int)in_eErrorLevel, in_playingID, akGameObjectID, in_audioNodeID, in_bIsBus);
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjID);
		PreGameObjectAPICall(in_gameObjID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_1((int)in_eError, (int)in_eErrorLevel, in_playingID, akGameObjectID, in_audioNodeID);
	}

	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjID);
		PreGameObjectAPICall(in_gameObjID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_2((int)in_eError, (int)in_eErrorLevel, in_playingID, akGameObjectID);
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjID);
		PreGameObjectAPICall(in_gameObjID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_0(in_pszError, (int)in_eErrorLevel, in_playingID, akGameObjectID, in_audioNodeID, in_bIsBus);
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjID);
		PreGameObjectAPICall(in_gameObjID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_1(in_pszError, (int)in_eErrorLevel, in_playingID, akGameObjectID, in_audioNodeID);
	}

	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjID);
		PreGameObjectAPICall(in_gameObjID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_2(in_pszError, (int)in_eErrorLevel, in_playingID, akGameObjectID);
	}

	public static AKRESULT GetPosition(GameObject in_GameObjectID, AkTransform out_rPosition)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPosition(GetAkGameObjectID(in_GameObjectID), AkTransform.getCPtr(out_rPosition));
	}

	public static AKRESULT GetListenerPosition(GameObject in_uIndex, AkTransform out_rPosition)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_uIndex);
		PreGameObjectAPICall(in_uIndex, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetListenerPosition(akGameObjectID, AkTransform.getCPtr(out_rPosition));
	}

	public static AKRESULT GetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, uint in_playingID, out float out_rValue, ref int io_rValueType)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetRTPCValue__SWIG_0(in_rtpcID, akGameObjectID, in_playingID, out out_rValue, ref io_rValueType);
	}

	public static AKRESULT GetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, uint in_playingID, out float out_rValue, ref int io_rValueType)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetRTPCValue__SWIG_1(in_pszRtpcName, akGameObjectID, in_playingID, out out_rValue, ref io_rValueType);
	}

	public static AKRESULT GetSwitch(uint in_switchGroup, GameObject in_gameObjectID, out uint out_rSwitchState)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSwitch__SWIG_0(in_switchGroup, akGameObjectID, out out_rSwitchState);
	}

	public static AKRESULT GetSwitch(string in_pstrSwitchGroupName, GameObject in_GameObj, out uint out_rSwitchState)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSwitch__SWIG_1(in_pstrSwitchGroupName, GetAkGameObjectID(in_GameObj), out out_rSwitchState);
	}

	public static AKRESULT GetGameObjectAuxSendValues(GameObject in_gameObjectID, AkAuxSendArray out_paAuxSendValues, ref uint io_ruNumSendValues)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetGameObjectAuxSendValues(akGameObjectID, out_paAuxSendValues.GetBuffer(), ref io_ruNumSendValues);
	}

	public static AKRESULT GetGameObjectDryLevelValue(GameObject in_EmitterID, GameObject in_ListenerID, out float out_rfControlValue)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_EmitterID);
		PreGameObjectAPICall(in_EmitterID, akGameObjectID);
		ulong akGameObjectID2 = GetAkGameObjectID(in_ListenerID);
		PreGameObjectAPICall(in_ListenerID, akGameObjectID2);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetGameObjectDryLevelValue(akGameObjectID, akGameObjectID2, out out_rfControlValue);
	}

	public static AKRESULT GetObjectObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_ListenerID, out float out_rfObstructionLevel, out float out_rfOcclusionLevel)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_EmitterID);
		PreGameObjectAPICall(in_EmitterID, akGameObjectID);
		ulong akGameObjectID2 = GetAkGameObjectID(in_ListenerID);
		PreGameObjectAPICall(in_ListenerID, akGameObjectID2);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetObjectObstructionAndOcclusion(akGameObjectID, akGameObjectID2, out out_rfObstructionLevel, out out_rfOcclusionLevel);
	}

	public static bool GetIsGameObjectActive(GameObject in_GameObjId)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_GameObjId);
		PreGameObjectAPICall(in_GameObjId, akGameObjectID);
		return AkSoundEnginePINVOKE.CSharp_GetIsGameObjectActive(akGameObjectID);
	}

	public static float GetMaxRadius(GameObject in_GameObjId)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_GameObjId);
		PreGameObjectAPICall(in_GameObjId, akGameObjectID);
		return AkSoundEnginePINVOKE.CSharp_GetMaxRadius(akGameObjectID);
	}

	public static AKRESULT GetPlayingIDsFromGameObject(GameObject in_GameObjId, ref uint io_ruNumIDs, uint[] out_aPlayingIDs)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_GameObjId);
		PreGameObjectAPICall(in_GameObjId, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPlayingIDsFromGameObject(akGameObjectID, ref io_ruNumIDs, out_aPlayingIDs);
	}

	public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, string in_imageSourceName, uint in_AuxBusID, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetImageSource__SWIG_0(in_srcID, AkImageSourceSettings.getCPtr(in_info), in_imageSourceName, in_AuxBusID, akGameObjectID);
	}

	public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveImageSource__SWIG_0(in_srcID, in_AuxBusID, akGameObjectID);
	}

	public static AKRESULT ClearImageSources(uint in_AuxBusID, GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearImageSources__SWIG_0(in_AuxBusID, akGameObjectID);
	}

	public static AKRESULT QueryReflectionPaths(GameObject in_gameObjectID, uint in_positionIndex, ref Vector3 out_listenerPos, ref Vector3 out_emitterPos, AkReflectionPathInfoArray out_aPaths, out uint io_uArraySize)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryReflectionPaths(akGameObjectID, in_positionIndex, ref out_listenerPos, ref out_emitterPos, out_aPaths.GetBuffer(), out io_uArraySize);
	}

	public static AKRESULT SetGameObjectInRoom(GameObject in_gameObjectID, ulong in_CurrentRoomID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectInRoom(akGameObjectID, in_CurrentRoomID);
	}

	public static AKRESULT SetEarlyReflectionsAuxSend(GameObject in_gameObjectID, uint in_auxBusID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetEarlyReflectionsAuxSend(akGameObjectID, in_auxBusID);
	}

	public static AKRESULT SetEarlyReflectionsVolume(GameObject in_gameObjectID, float in_fSendVolume)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetEarlyReflectionsVolume(akGameObjectID, in_fSendVolume);
	}

	public static AKRESULT QueryDiffractionPaths(GameObject in_gameObjectID, uint in_positionIndex, ref Vector3 out_listenerPos, ref Vector3 out_emitterPos, AkDiffractionPathInfoArray out_aPaths, out uint io_uArraySize)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryDiffractionPaths(akGameObjectID, in_positionIndex, ref out_listenerPos, ref out_emitterPos, out_aPaths.GetBuffer(), out io_uArraySize);
	}

	public static AKRESULT RegisterGameObjInternal(GameObject in_GameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal(GetAkGameObjectID(in_GameObj));
	}

	public static AKRESULT UnregisterGameObjInternal(GameObject in_GameObj)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterGameObjInternal(GetAkGameObjectID(in_GameObj));
	}

	public static AKRESULT RegisterGameObjInternal_WithName(GameObject in_GameObj, string in_pszObjName)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal_WithName(GetAkGameObjectID(in_GameObj), in_pszObjName);
	}

	public static AKRESULT SetObjectPosition(GameObject in_GameObjectID, Vector3 Pos, Vector3 Front, Vector3 Top)
	{
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition(GetAkGameObjectID(in_GameObjectID), Pos, Front, Top);
	}

	public static AKRESULT SetListeners(GameObject in_emitterGameObj, ulong[] in_pListenerGameObjs, uint in_uNumListeners)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_emitterGameObj);
		PreGameObjectAPICall(in_emitterGameObj, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListeners(akGameObjectID, in_pListenerGameObjs, in_uNumListeners);
	}

	public static AKRESULT RegisterSpatialAudioListener(GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterSpatialAudioListener(akGameObjectID);
	}

	public static AKRESULT UnregisterSpatialAudioListener(GameObject in_gameObjectID)
	{
		ulong akGameObjectID = GetAkGameObjectID(in_gameObjectID);
		PreGameObjectAPICall(in_gameObjectID, akGameObjectID);
		return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterSpatialAudioListener(akGameObjectID);
	}
}
