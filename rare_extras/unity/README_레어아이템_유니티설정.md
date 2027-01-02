# 마음씨 레어 아이템 - 유니티 설정 (의찬님 참고)

## 1. 발광 (초승달 가로등 / 금빛 성화대)
- rare_sadness_002, rare_achievement_002 FBX 안에 발광(Emission) 텍스처가 들어 있어요.
- 임포트 후 머티리얼 Emission이 꺼져 있으면: Emission 체크 → Emission Map에 `emission/<코드>_emission.png` → 색 흰색, 강도 1~2.
- 주변까지 은은하게 빛나 보이려면 URP Bloom을 약하게 (Threshold 0.9, Intensity 0.3~0.5).

## 2. 물결 / 흐르는 물 (`WaterRipple.cs`)
스크립트는 물 머티리얼의 텍스처를 천천히 흘려서 움직이게 해요. 폴리곤 추가가 없어서 퀘스트에서도 가벼워요.

### 슬픔 호수 (rare_sadness_001) — 머티리얼 0 테두리 / 1 `pond_water`
- pond_water: URP Lit, Surface Transparent, Base Color #2E5C9A (알파 0.8), Smoothness 0.9, Metallic 0
- Normal Map: `unity/pond_water_normal.png` (Texture Type = Normal map), 강도 0.5~1
- 오브젝트에 WaterRipple 추가 (기본값 그대로 OK)

### 기쁨 분수대 (rare_joy_001) — 머티리얼 0 금빛 몸체 / 1 `fountain_water`(수면) / 2 `fountain_fall`(떨어지는 물줄기)
- fountain_water, fountain_fall 둘 다:
  - URP Lit, Surface Opaque (또는 Transparent 알파 0.9), Smoothness 0.85, Metallic 0
  - Base Map: `unity/fountain_water_gold.png`
  - Normal Map: `unity/fountain_water_normal.png` (강도 0.5)
  - Emission 켜기 (색은 스크립트가 금빛으로 넣어줘요)
- 오브젝트에 WaterRipple 추가 → 컴포넌트 ⋮ 메뉴 → Reset 누르면 분수대용 값(수면 살랑 + 물줄기 아래로 흐름)이 자동으로 들어가요.
- 물줄기 방향이 거꾸로 흐르면 Layer 2의 flowSpeed Y를 +0.6으로 바꿔 주세요.
- (선택) 물줄기 떨어지는 자리에 물보라: Particle System, Shape=Circle(반지름 0.6), Start Speed 0.3, Size 0.03~0.06, 금빛 Additive 머티리얼, Rate 30.
