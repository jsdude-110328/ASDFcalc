module ASDFcalc.Funs

let rec fibbo (x: int) =
    match x with
    | n when n < 0 -> 0I
    | 1 -> 1I
    | 2 -> 2I
    | _ -> fibbo (x - 1) + fibbo (x - 2) // 피보나치 수열 연산

let rec fact (x: int) =
    match x with
    | n when n < 0 -> 0I
    | 0
    | 1 -> 1I
    | _ -> (bigint x) * fact (x - 1) // 팩토리얼 연산

let npr (n: int) (r: int) =
    if 0 <= r && r <= n then (fact n) / (fact (n - r)) else 0I // 수열 연산

let ncr (n: int) (r: int) = (npr n r) / (fact r)
// 조합 연산

let modpow (bse: int) (exp: int) (m: int) : bigint =
    let bigBase = bigint bse
    let bigM = bigint m

    let rec loop (bar: int) (rslt: bigint) =
        if bar = 0 then
            rslt
        else if bar > 0 then
            loop (bar - 1) ((bigBase * rslt) % bigM)
        else
            0I

    loop exp 1I // RSA 함수를 위한 헬퍼 함수

let rec gcd (a: int) (b: int) =
    let x = max a b
    let y = min a b
    if y = 0 then x else gcd y (x % y)

let lcm (a: int) (b: int) = a * b / (gcd a b)

let primeTest (n: int) =
    match n with
    | n when n <= 1 -> false
    | _ ->
        let numList = List.init ((float n) |> sqrt |> floor |> int) (fun i -> i + 1)
        numList |> List.tail |> List.filter (fun x -> n % x = 0) |> List.isEmpty
