# Project Maintenance Rules

- Develop, build, test and release only the RimWorld 1.7 version of this mod, using .NET 10 and the installed RimWorld 1.7 assemblies.
- RimWorld 1.5 and 1.6 support has been retired. Do not restore old version directories, projects, load folders or metadata. Historical versions remain available in Git history.
- Runtime content belongs under 1.7/ and shared Cont/; maintained C# projects belong under Source/1.7/. Preserve shared art and asset authoring sources.
- Follow C# one-top-level-type-per-file structure: each .cs file must declare only one top-level type matching its filename; small private nested helper types used strictly inside their enclosing class are allowed.
- Use Rimsage MCP to verify RimWorld types, methods, Defs and API compatibility when relevant; verify against the installed 1.7 assemblies and runtime as well.
- The 1.7 series must work without the Anomaly DLC. Do not introduce mandatory DLC metadata, Def, asset or unguarded runtime dependencies. Validate with Anomaly disabled using the Core Tools/1.7 test profiles.
- Keep package IDs, Def names and save data stable unless a deliberate migration is implemented.
- Maintain all abnormality content exclusively in LC Abnormalities (DarthCY.LC.Abnormalities). Legacy standalone abnormality mods (OneSin, Laetitia, MeatLantern, BurrowingHeaven, SevenSin Entity, Portrait of Another World) are retired and no longer updated.
- Write Git commit subjects, bodies and change summaries in Chinese unless the user explicitly requests another language.
- If a Git commit is made through Codex, set the commit author identity to GPT-5 <gpt-5@codex.local>.

## PNG 原稿与运行图集

- 在当前 Mod 根目录的 `ArtSource/` 永久保存原始 PNG，按游戏加载目录镜像相对路径。比如 `Cont/Textures/Things/X.png` 的原稿位于 `ArtSource/Cont/Textures/Things/X.png`。版本目录和 HAR 条件目录同理。原稿随仓库保留，禁止把 `ArtSource` 加入 `LoadFolders.xml`。
- 绘制、生成和校对使用原稿。运行贴图仅使用 PNG，不生成 DDS 或贴图压缩包。不要从运行图集覆盖原稿。保留 `About/Preview.png`、工作室导出和非运行参考图的原格式。
- 在本仓库根目录执行 `python "../LC Anomaly Core/Tools/1.7/BuildTextures.py" --build --mod "LC-Anomaly-AnimationStudio"` 重建，将 `--build` 换为 `--check` 复核。依赖见脚本首部。原稿、`ArtSource/TextureIndex.tsv`、运行 PNG 和生成的 `1.7/LCAtlas.tsv`（如有）一同纳入 Git。
- 只给 LC 自己按区域取样的内容做离线图集，保留逻辑画布与中心。原版、HAR、CE 直接寻址的资源保留独立 PNG 路径。调整分组后检查方向、边缘、不同缩放与读档。详见 `../LC Anomaly Core/Docs/LC_RENDERING_1.7.md`。
- 工作室当前无自带运行贴图，不需生成空目录或索引。
